using System.Globalization;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using DeLaSur.Application.Abstractions.Payments;
using DeLaSur.SharedKernel;
using Microsoft.Extensions.Configuration;

namespace DeLaSur.Infrastructure.Payments;

internal sealed class IzipayPaymentGateway(IHttpClientFactory httpClientFactory, IConfiguration configuration) : IStorePaymentGateway
{
    public bool Enabled => configuration.GetValue<bool>("Izipay:Enabled");
    public bool IsConfigured => !string.IsNullOrWhiteSpace(configuration["Izipay:MerchantCode"]) &&
        !string.IsNullOrWhiteSpace(configuration["Izipay:ApiKey"]) && !string.IsNullOrWhiteSpace(configuration["Izipay:PublicKey"]);

    public async Task<Result<PaymentSession>> CreateSessionAsync(PaymentSessionRequest request, CancellationToken cancellationToken)
    {
        string merchantCode = configuration["Izipay:MerchantCode"] ?? string.Empty;
        string apiKey = configuration["Izipay:ApiKey"] ?? string.Empty;
        string publicKey = configuration["Izipay:PublicKey"] ?? string.Empty;
        string transactionId = request.TransactionId;
        string orderNumber = $"DLS{transactionId}";
        decimal amount = request.Amount;
        string currency = request.Currency;
        string environmentName = configuration.GetValue<bool>("Izipay:UseSandbox") ? "Sandbox" : "Production";
        string apiBaseUrl = configuration[$"Izipay:{environmentName}ApiUrl"] ?? string.Empty;
        using var tokenRequest = new HttpRequestMessage(HttpMethod.Post, $"{apiBaseUrl}/security/v1/Token/Generate");
        tokenRequest.Headers.Add("transactionId", transactionId);
        tokenRequest.Content = JsonContent.Create(new { requestSource = "ECOMMERCE", merchantCode, orderNumber, publicKey = apiKey, amount = amount.ToString("F2", CultureInfo.InvariantCulture) });
        using HttpResponseMessage tokenResponse = await httpClientFactory.CreateClient("Izipay").SendAsync(tokenRequest, cancellationToken);
        using JsonDocument tokenPayload = await JsonDocument.ParseAsync(await tokenResponse.Content.ReadAsStreamAsync(cancellationToken), cancellationToken: cancellationToken);
        if (!tokenResponse.IsSuccessStatusCode || !tokenPayload.RootElement.TryGetProperty("response", out JsonElement response) ||
            !response.TryGetProperty("token", out JsonElement tokenElement))
        {
            return Result.Failure<PaymentSession>(Error.Failure("Store.PaymentGatewayFailed", "Izipay no pudo iniciar la sesión de pago."));
        }

        string sdkUrl = configuration[$"Izipay:{environmentName}SdkUrl"] ?? string.Empty;
        sdkUrl = $"{sdkUrl}?mode=embedded&container=izipay-payment-form";
        string documentType = request.Billing.InvoiceType == 1 ? "RUC" : "DNI";
        return new PaymentSession(tokenElement.GetString(), publicKey, new Uri(sdkUrl, UriKind.Absolute), new
            {
                transactionId,
                action = "pay",
                merchantCode,
                order = new
                {
                    orderNumber,
                    currency,
                    amount = amount.ToString("F2", CultureInfo.InvariantCulture),
                    processType = "AT",
                    merchantBuyerId = $"DLS{request.CustomerId}",
                    dateTimeTransaction = DateTime.UtcNow.ToString("yyyyMMddHHmmssff", CultureInfo.InvariantCulture),
                    payMethod = "CARD"
                },
                billing = new
                {
                    firstName = request.FirstName,
                    lastName = request.LastName,
                    email = request.Email,
                    phoneNumber = request.Billing.PhoneNumber.Trim(),
                    street = request.Billing.Street.Trim(),
                    city = request.Billing.City.Trim(),
                    state = request.Billing.State.Trim(),
                    country = "PE",
                    postalCode = request.Billing.PostalCode.Trim(),
                    documentType,
                    document = request.Billing.CustomerDocumentNumber.Trim()
                },
                render = new { typeForm = "embedded", container = "#izipay-payment-form", showButtonProcessForm = true },
                urlIPN = configuration["Izipay:NotificationUrl"]
            });
    }

    public bool IsValidSignature(string payload, string signature)
    {
        string? hashKey = configuration["Izipay:HashKey"];
        if (string.IsNullOrWhiteSpace(hashKey) || string.IsNullOrWhiteSpace(signature))
        {
            return false;
        }
        byte[] expected = HMACSHA256.HashData(Encoding.UTF8.GetBytes(hashKey), Encoding.UTF8.GetBytes(payload));
        byte[] provided;
        try { provided = Convert.FromBase64String(signature); }
        catch (FormatException) { return false; }
        return CryptographicOperations.FixedTimeEquals(expected, provided);
    }


    public Result<PaymentReceipt> ReadReceipt(string payload)
    {
        try
        {
            using var document = JsonDocument.Parse(payload);
            JsonElement response = document.RootElement.GetProperty("response");
            JsonElement order = response.GetProperty("order")[0];
            string merchantCode = response.GetProperty("merchant").GetProperty("merchantCode").GetString() ?? string.Empty;
            if (merchantCode != configuration["Izipay:MerchantCode"])
            {
                return Result.Failure<PaymentReceipt>(Error.Problem("Store.InvalidMerchant", "El monto o comercio de la operación no coincide."));
            }
            decimal amount = decimal.Parse(order.GetProperty("amount").GetString() ?? "0", CultureInfo.InvariantCulture);
            string currency = order.GetProperty("currency").GetString() ?? string.Empty;
            return new PaymentReceipt(amount, currency);
        }
        catch (Exception exception) when (exception is JsonException or KeyNotFoundException or InvalidOperationException or FormatException or IndexOutOfRangeException or OverflowException)
        {
            return Result.Failure<PaymentReceipt>(Error.Problem("Store.InvalidPaymentPayload", "Respuesta de Izipay inválida."));
        }
    }
}
