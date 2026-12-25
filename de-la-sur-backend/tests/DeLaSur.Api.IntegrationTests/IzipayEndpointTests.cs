using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using Xunit;

namespace DeLaSur.Api.IntegrationTests;

public sealed class IzipayEndpointTests(ApiWebApplicationFactory factory)
    : IClassFixture<ApiWebApplicationFactory>
{
    [Fact]
    public async Task Payment_status_reports_that_Izipay_is_disabled()
    {
        using HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync("/api/store/payments/status");
        string body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("\"enabled\":false", body);
        Assert.Contains("\"checkoutEnabled\":false", body);
        Assert.Contains("\"bypassPaymentGateway\":false", body);
    }

    [Fact]
    public async Task Checkout_returns_service_unavailable_when_Izipay_is_disabled()
    {
        using HttpClient client = factory.CreateAuthenticatedClient();

        HttpResponseMessage response = await client.PostAsJsonAsync("/api/store/checkout", new
        {
            invoiceType = 2,
            customerDocumentNumber = "76543210",
            phoneNumber = "999999999",
            street = "Av. Principal 123",
            city = "Lima",
            state = "Lima",
            postalCode = "15001",
            items = new[] { new { itemStockId = 1, quantity = 1 } }
        });

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }

    [Fact]
    public async Task Notification_rejects_invalid_signature()
    {
        using HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.PostAsJsonAsync(
            "/api/store/payments/izipay/notification",
            new { code = "00", payloadHttp = "{}", signature = "invalid", transactionId = "unknown" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Notification_with_valid_signature_returns_not_found_for_unknown_transaction()
    {
        const string payload = "{}";
        const string hashKey = "integration-izipay-hash-key";
        string signature = Convert.ToBase64String(HMACSHA256.HashData(
            Encoding.UTF8.GetBytes(hashKey), Encoding.UTF8.GetBytes(payload)));
        using HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.PostAsJsonAsync(
            "/api/store/payments/izipay/notification",
            new { code = "00", payloadHttp = payload, signature, transactionId = "unknown" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
