using System.Net;
using System.Text;
using System.Text.Json;
using DeLaSur.Application.Abstractions.ElectronicInvoicing;
using DeLaSur.Domain.Billing;
using DeLaSur.Infrastructure.ElectronicInvoicing;
using DeLaSur.Infrastructure.Email;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Xunit;

namespace DeLaSur.Application.Tests;

public sealed class ExternalProviderTests
{
    [Fact]
    public async Task Nubefact_sandbox_returns_accepted_without_calling_http()
    {
        using var handler = new StubHttpMessageHandler(_ =>
            Task.FromException<HttpResponseMessage>(new InvalidOperationException("HTTP should not be called.")));
        NubefactElectronicInvoiceProvider provider = CreateNubefactProvider(handler, new NubefactOptions
        {
            UseSandbox = true,
            IssuerRuc = "20123456789"
        });

        ElectronicInvoiceSubmission result = await provider.SubmitAsync(CreateInvoiceRequest(), default);

        Assert.Equal(ElectronicInvoiceStatusCode.Accepted, result.Status);
        Assert.Contains("20123456789", result.Message);
        Assert.Equal("https://sandbox.nubefact.local/B001-12", result.DocumentReference);
        Assert.Equal(0, handler.CallCount);
    }

    [Fact]
    public async Task Nubefact_sends_authorization_and_maps_accepted_response()
    {
        using var handler = new StubHttpMessageHandler(request =>
        {
            Assert.Equal("secret-token", request.Headers.GetValues("Authorization").Single());
            Assert.Equal("https://nubefact.test/api", request.RequestUri!.ToString());
            return Task.FromResult(JsonResponse(HttpStatusCode.OK,
                """{"aceptada_por_sunat":true,"sunat_description":"Aceptado","enlace":"https://document.test/1"}"""));
        });
        NubefactElectronicInvoiceProvider provider = CreateNubefactProvider(handler, ProductionNubefactOptions());

        ElectronicInvoiceSubmission result = await provider.SubmitAsync(CreateInvoiceRequest(), default);

        Assert.Equal(ElectronicInvoiceStatusCode.Accepted, result.Status);
        Assert.Equal("Aceptado", result.Message);
        Assert.Equal("https://document.test/1", result.DocumentReference);
        Assert.Equal(1, handler.CallCount);
    }

    [Fact]
    public async Task Nubefact_maps_provider_rejection_without_throwing()
    {
        using var handler = new StubHttpMessageHandler(_ => Task.FromResult(
            JsonResponse(HttpStatusCode.UnprocessableEntity, """{"errors":"RUC inválido"}""")));
        NubefactElectronicInvoiceProvider provider = CreateNubefactProvider(handler, ProductionNubefactOptions());

        ElectronicInvoiceSubmission result = await provider.SubmitAsync(CreateInvoiceRequest(), default);

        Assert.Equal(ElectronicInvoiceStatusCode.Rejected, result.Status);
        Assert.Equal("RUC inválido", result.Message);
        Assert.Null(result.DocumentReference);
    }

    [Theory]
    [InlineData("{\"aceptada_por_sunat\":false,\"sunat_description\":null}")]
    [InlineData("{}")]
    public async Task Nubefact_keeps_unconfirmed_documents_pending(string json)
    {
        using var handler = new StubHttpMessageHandler(_ => Task.FromResult(JsonResponse(HttpStatusCode.OK, json)));
        ElectronicInvoiceSubmission result = await CreateNubefactProvider(handler, ProductionNubefactOptions())
            .SubmitAsync(CreateInvoiceRequest(), default);
        Assert.Equal(ElectronicInvoiceStatusCode.Pending, result.Status);
    }

    [Fact]
    public async Task Nubefact_consults_existing_document_and_maps_explicit_rejection()
    {
        using var handler = new StubHttpMessageHandler(async request =>
        {
            using var payload = JsonDocument.Parse(await request.Content!.ReadAsStringAsync());
            Assert.Equal("consultar_comprobante", payload.RootElement.GetProperty("operacion").GetString());
            Assert.Equal("B001", payload.RootElement.GetProperty("serie").GetString());
            Assert.Equal(12, payload.RootElement.GetProperty("numero").GetInt32());
            Assert.False(payload.RootElement.TryGetProperty("items", out _));
            return JsonResponse(HttpStatusCode.OK,
                """{"aceptada_por_sunat":false,"sunat_responsecode":"2001","sunat_description":"Documento rechazado"}""");
        });
        ElectronicInvoiceSubmission result = await CreateNubefactProvider(handler, ProductionNubefactOptions())
            .ConsultAsync(ElectronicInvoiceType.Receipt, "B001", 12, default);
        Assert.Equal(ElectronicInvoiceStatusCode.Rejected, result.Status);
        Assert.Equal("Documento rechazado", result.Message);
    }

    [Fact]
    public async Task Failed_consultation_does_not_become_a_document_rejection()
    {
        using var handler = new StubHttpMessageHandler(_ => Task.FromResult(JsonResponse(HttpStatusCode.ServiceUnavailable, "{}")));
        await Assert.ThrowsAsync<HttpRequestException>(() => CreateNubefactProvider(handler, ProductionNubefactOptions())
            .ConsultAsync(ElectronicInvoiceType.Receipt, "B001", 12, default));
    }

    [Fact]
    public async Task Resend_requires_credentials_before_calling_http()
    {
        using var handler = new StubHttpMessageHandler(_ =>
            Task.FromException<HttpResponseMessage>(new InvalidOperationException("HTTP should not be called.")));
        ResendEmailSender sender = CreateResendSender(handler, new Dictionary<string, string?>());

        InvalidOperationException error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            sender.SendAsync("cliente@example.com", "Asunto", "<p>Mensaje</p>", default));

        Assert.Contains("configurado", error.Message);
        Assert.Equal(0, handler.CallCount);
    }

    [Fact]
    public async Task Resend_sends_bearer_token_and_email_payload()
    {
        using var handler = new StubHttpMessageHandler(async request =>
        {
            Assert.Equal("Bearer", request.Headers.Authorization!.Scheme);
            Assert.Equal("resend-key", request.Headers.Authorization.Parameter);
            using var payload = JsonDocument.Parse(await request.Content!.ReadAsStringAsync());
            Assert.Equal("ventas@delasur.pe", payload.RootElement.GetProperty("from").GetString());
            Assert.Equal("cliente@example.com", payload.RootElement.GetProperty("to")[0].GetString());
            Assert.Equal("Asunto", payload.RootElement.GetProperty("subject").GetString());
            return JsonResponse(HttpStatusCode.OK, """{"id":"email-1"}""");
        });
        ResendEmailSender sender = CreateResendSender(handler, EmailConfiguration());

        await sender.SendAsync("cliente@example.com", "Asunto", "<p>Mensaje</p>", default);

        Assert.Equal(1, handler.CallCount);
    }

    [Fact]
    public async Task Resend_propagates_provider_http_error()
    {
        using var handler = new StubHttpMessageHandler(_ =>
            Task.FromResult(JsonResponse(HttpStatusCode.TooManyRequests, "{}")));
        ResendEmailSender sender = CreateResendSender(handler, EmailConfiguration());

        HttpRequestException error = await Assert.ThrowsAsync<HttpRequestException>(() =>
            sender.SendAsync("cliente@example.com", "Asunto", "<p>Mensaje</p>", default));

        Assert.Equal(HttpStatusCode.TooManyRequests, error.StatusCode);
    }

    private static NubefactElectronicInvoiceProvider CreateNubefactProvider(
        HttpMessageHandler handler, NubefactOptions options) =>
        new(Options.Create(options), new StubHttpClientFactory("Nubefact", handler));

    private static ResendEmailSender CreateResendSender(
        HttpMessageHandler handler, IDictionary<string, string?> values) =>
        new(new StubHttpClientFactory("Resend", handler),
            new ConfigurationBuilder().AddInMemoryCollection(values).Build());

    private static NubefactOptions ProductionNubefactOptions() => new()
    {
        Route = "https://nubefact.test/api",
        Token = "secret-token",
        IssuerRuc = "20123456789"
    };

    private static Dictionary<string, string?> EmailConfiguration() => new()
    {
        ["Email:ResendApiKey"] = "resend-key",
        ["Email:From"] = "ventas@delasur.pe"
    };

    private static ElectronicInvoiceSubmissionRequest CreateInvoiceRequest() =>
        new(ElectronicInvoiceType.Receipt, "B001", 12, "76543210", "Cliente", 118m, 18m,
            [new ElectronicInvoiceLine(1, "Anillo", 2, 59m)]);

    private static HttpResponseMessage JsonResponse(HttpStatusCode status, string json) => new(status)
    {
        Content = new StringContent(json, Encoding.UTF8, "application/json")
    };

    private sealed class StubHttpClientFactory(string expectedName, HttpMessageHandler handler)
        : IHttpClientFactory
    {
        public HttpClient CreateClient(string name)
        {
            Assert.Equal(expectedName, name);
            return new HttpClient(handler, disposeHandler: false);
        }
    }

    private sealed class StubHttpMessageHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, Task<HttpResponseMessage>> responseFactory;
        public int CallCount { get; private set; }

        public StubHttpMessageHandler(Func<HttpRequestMessage, Task<HttpResponseMessage>> responseFactory) =>
            this.responseFactory = responseFactory;

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            CallCount++;
            return await responseFactory(request);
        }
    }
}
