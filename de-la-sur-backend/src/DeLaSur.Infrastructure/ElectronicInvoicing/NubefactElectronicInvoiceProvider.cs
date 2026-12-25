using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using DeLaSur.Application.Abstractions.ElectronicInvoicing;
using DeLaSur.Domain.Billing;
using Microsoft.Extensions.Options;

namespace DeLaSur.Infrastructure.ElectronicInvoicing;

internal sealed class NubefactElectronicInvoiceProvider(
    IOptions<NubefactOptions> options,
    IHttpClientFactory httpClientFactory) : IElectronicInvoiceProvider
{
    public async Task<ElectronicInvoiceSubmission> SubmitAsync(
        ElectronicInvoiceSubmissionRequest request,
        CancellationToken cancellationToken)
    {
        NubefactOptions configuration = options.Value;
        if (configuration.UseSandbox)
        {
            string documentUrl = $"https://sandbox.nubefact.local/{request.Series}-{request.Number}";
            return new ElectronicInvoiceSubmission(
                ElectronicInvoiceStatusCode.Accepted,
                $"Sandbox: {request.Type} {request.Series}-{request.Number} accepted for {configuration.IssuerRuc}.",
                documentUrl);
        }

        return await SubmitToNubefactAsync(configuration, request, cancellationToken);
    }

    private async Task<ElectronicInvoiceSubmission> SubmitToNubefactAsync(
        NubefactOptions configuration,
        ElectronicInvoiceSubmissionRequest request,
        CancellationToken cancellationToken)
    {
        decimal taxableTotal = request.Total - request.TaxTotal;
        Dictionary<string, object?> payload = new()
        {
            ["operacion"] = "generar_comprobante",
            ["tipo_de_comprobante"] = (int)request.Type,
            ["serie"] = request.Series,
            ["numero"] = request.Number,
            ["sunat_transaction"] = 1,
            ["cliente_tipo_de_documento"] = request.CustomerDocumentNumber.Length == 8 ? 1 : 6,
            ["cliente_numero_de_documento"] = request.CustomerDocumentNumber,
            ["cliente_denominacion"] = request.CustomerName,
            ["cliente_direccion"] = string.Empty,
            ["cliente_email"] = string.Empty,
            ["fecha_de_emision"] = DateTime.UtcNow.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture),
            ["fecha_de_vencimiento"] = string.Empty,
            ["moneda"] = 1,
            ["porcentaje_de_igv"] = 18,
            ["total_gravada"] = taxableTotal,
            ["total_inafecta"] = string.Empty,
            ["total_exonerada"] = string.Empty,
            ["total_igv"] = request.TaxTotal,
            ["total_gratuita"] = string.Empty,
            ["total_otros_cargos"] = string.Empty,
            ["total"] = request.Total,
            ["detraccion"] = false,
            ["observaciones"] = string.Empty,
            ["enviar_automaticamente_a_la_sunat"] = true,
            ["enviar_automaticamente_al_cliente"] = false,
            ["cancelado"] = true,
            ["items"] = request.Items.Select(line => CreateItemPayload(line)).ToArray()
        };

        return await SendAsync(configuration, payload, false, cancellationToken);
    }

    public Task<ElectronicInvoiceSubmission> ConsultAsync(
        ElectronicInvoiceType type, string series, int number, CancellationToken cancellationToken) =>
        SendAsync(options.Value, new Dictionary<string, object?>
        {
            ["operacion"] = "consultar_comprobante",
            ["tipo_de_comprobante"] = (int)type,
            ["serie"] = series,
            ["numero"] = number
        }, true, cancellationToken);

    private async Task<ElectronicInvoiceSubmission> SendAsync(
        NubefactOptions configuration, Dictionary<string, object?> payload, bool consultation,
        CancellationToken cancellationToken)
    {
        HttpClient client = httpClientFactory.CreateClient("Nubefact");
        using HttpRequestMessage httpRequest = new(HttpMethod.Post, configuration.Route)
        {
            Content = JsonContent.Create(payload)
        };
        httpRequest.Headers.Add("Authorization", configuration.Token);
        using HttpResponseMessage response = await client.SendAsync(httpRequest, cancellationToken);
        // A failed lookup or temporary HTTP error is not a rejection of the document.
        if (consultation || (int)response.StatusCode >= 500 || (int)response.StatusCode == 429)
        {
            response.EnsureSuccessStatusCode();
        }
        string responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
        using var document = JsonDocument.Parse(responseBody);
        JsonElement root = document.RootElement;
        string? providerError = GetString(root, "errors");
        if (consultation && !string.IsNullOrWhiteSpace(providerError))
        {
            throw new HttpRequestException(providerError);
        }
        if (!response.IsSuccessStatusCode || !string.IsNullOrWhiteSpace(providerError))
        {
            return new ElectronicInvoiceSubmission(ElectronicInvoiceStatusCode.Rejected,
                providerError ?? $"Nubefact returned HTTP {(int)response.StatusCode}.", null);
        }

        bool accepted = root.TryGetProperty("aceptada_por_sunat", out JsonElement acceptedElement)
            && acceptedElement.ValueKind == JsonValueKind.True;
        string? description = GetString(root, "sunat_description");
        string? reference = GetString(root, "enlace");
        if (accepted)
        {
            return new(ElectronicInvoiceStatusCode.Accepted, description ?? "Aceptado por SUNAT.", reference);
        }

        string? responseCode = root.TryGetProperty("sunat_responsecode", out JsonElement code)
            ? code.ToString() : null;
        // A definitive negative SUNAT response includes its code and description.
        bool rejected = !string.IsNullOrWhiteSpace(responseCode) && responseCode != "0"
            && !string.IsNullOrWhiteSpace(description);
        return new(rejected ? ElectronicInvoiceStatusCode.Rejected : ElectronicInvoiceStatusCode.Pending,
            rejected ? description! : "Pendiente de confirmación de SUNAT. Se consultará nuevamente el comprobante.", reference);
    }

    private static Dictionary<string, object?> CreateItemPayload(ElectronicInvoiceLine line)
    {
        decimal lineTotal = line.Quantity * line.UnitPrice;
        decimal lineTaxableTotal = decimal.Round(lineTotal / 1.18m, 2, MidpointRounding.AwayFromZero);
        decimal lineTax = lineTotal - lineTaxableTotal;

        return new Dictionary<string, object?>
        {
            ["unidad_de_medida"] = "NIU",
            ["codigo"] = line.ItemId.ToString(CultureInfo.InvariantCulture),
            ["descripcion"] = line.Name,
            ["cantidad"] = line.Quantity,
            ["valor_unitario"] = decimal.Round(lineTaxableTotal / line.Quantity, 2, MidpointRounding.AwayFromZero),
            ["precio_unitario"] = line.UnitPrice,
            ["subtotal"] = lineTaxableTotal,
            ["tipo_de_igv"] = 1,
            ["igv"] = lineTax,
            ["total"] = lineTotal,
            ["anticipo_regularizacion"] = false
        };
    }

    private static string? GetString(JsonElement root, string propertyName) =>
        root.TryGetProperty(propertyName, out JsonElement value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;
}




