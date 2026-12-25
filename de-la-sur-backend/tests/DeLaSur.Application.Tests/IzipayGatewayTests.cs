using System.Net;
using System.Text;
using System.Text.Json;
using DeLaSur.Application.Abstractions.Payments;
using DeLaSur.Infrastructure.Payments;
using DeLaSur.SharedKernel;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace DeLaSur.Application.Tests;

public sealed class IzipayGatewayTests
{
    [Fact]
    public async Task Gateway_preserves_session_contract_and_sends_server_amount()
    {
        using var handler = new TokenHandler();
        using var client = new HttpClient(handler);
        IConfiguration configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Izipay:Enabled"] = "true",
            ["Izipay:UseSandbox"] = "true",
            ["Izipay:MerchantCode"] = "merchant",
            ["Izipay:ApiKey"] = "api-key",
            ["Izipay:PublicKey"] = "public-key",
            ["Izipay:SandboxApiUrl"] = "https://gateway.example.test",
            ["Izipay:SandboxSdkUrl"] = "https://gateway.example.test/sdk.js"
        }).Build();
        var gateway = new IzipayPaymentGateway(new ClientFactory(client), configuration);

        Result<PaymentSession> result = await gateway.CreateSessionAsync(new("tx123", 236m, "PEN", 1,
            "Test", "Customer", "customer@example.test", new(2, "76543210", "999999999", "Street", "Lima", "Lima", "15001")), default);

        Assert.True(result.IsSuccess);
        Assert.Equal("payment-token", result.Value.Authorization);
        Assert.Equal("public-key", result.Value.PublicKey);
        Assert.Contains("mode=embedded", result.Value.SdkUrl.Query);
        using var config = JsonDocument.Parse(JsonSerializer.Serialize(result.Value.Config));
        Assert.Equal("tx123", config.RootElement.GetProperty("transactionId").GetString());
        Assert.Equal("236.00", config.RootElement.GetProperty("order").GetProperty("amount").GetString());
        Assert.Equal("DNI", config.RootElement.GetProperty("billing").GetProperty("documentType").GetString());
    }

    private sealed class ClientFactory(HttpClient client) : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => client;
    }

    private sealed class TokenHandler : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Assert.Equal("tx123", request.Headers.GetValues("transactionId").Single());
            Assert.Equal("/security/v1/Token/Generate", request.RequestUri!.AbsolutePath);
            using var body = JsonDocument.Parse(await request.Content!.ReadAsStringAsync(cancellationToken));
            Assert.Equal("236.00", body.RootElement.GetProperty("amount").GetString());
            Assert.Equal("DLStx123", body.RootElement.GetProperty("orderNumber").GetString());
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""{"response":{"token":"payment-token"}}""", Encoding.UTF8, "application/json")
            };
        }
    }
}
