using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using DeLaSur.Domain.Users;
using Xunit;

namespace DeLaSur.Api.IntegrationTests;

public sealed class ComplaintWorkflowEndpointTests(ApiWebApplicationFactory factory)
    : IClassFixture<ApiWebApplicationFactory>
{
    [Fact]
    public async Task Complaint_can_be_created_tracked_answered_and_reopened()
    {
        factory.EmailSender.Clear();
        const string documentNumber = "76543210";
        const string customerEmail = "complaint-workflow@example.com";
        using HttpClient publicClient = factory.CreateClient();
        var complaint = new
        {
            consumerName = "Cliente Reclamo",
            documentType = "DNI",
            documentNumber,
            address = "Av. Principal 123",
            phone = "999888777",
            email = customerEmail,
            isMinor = false,
            representativeName = (string?)null,
            representativeAddress = (string?)null,
            representativePhone = (string?)null,
            representativeEmail = (string?)null,
            goodType = "Product",
            goodDescription = "Anillo de prueba",
            claimedAmount = 250m,
            type = "Claim",
            detail = "El producto presenta una falla visible.",
            request = "Solicito el cambio del producto."
        };

        HttpResponseMessage creation = await publicClient.PostAsJsonAsync("/api/Complaints", complaint);
        string code = await GetStringProperty(creation, "code");

        Assert.Equal(HttpStatusCode.Created, creation.StatusCode);
        Assert.StartsWith("DLS-", code);
        Assert.Contains(factory.EmailSender.Messages,
            message => message.Recipient == customerEmail && message.Subject.Contains(code));

        HttpResponseMessage initialTracking = await publicClient.GetAsync(
            $"/api/Complaints/track?code={Uri.EscapeDataString(code)}&documentNumber={documentNumber}");
        Assert.Equal(HttpStatusCode.OK, initialTracking.StatusCode);
        Assert.Equal("Pending", await GetStringProperty(initialTracking, "status"));

        (HttpClient adminClient, int complaintId) = await CreateAdminClientAndGetComplaintId(code);
        using (adminClient)
        {
            HttpResponseMessage response = await adminClient.PutAsJsonAsync(
                $"/api/Complaints/{complaintId}/response",
                new { response = "Su solicitud fue aprobada." });
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

            HttpResponseMessage answeredTracking = await publicClient.GetAsync(
                $"/api/Complaints/track?code={Uri.EscapeDataString(code)}&documentNumber={documentNumber}");
            Assert.Equal(HttpStatusCode.OK, answeredTracking.StatusCode);
            Assert.Equal("Answered", await GetStringProperty(answeredTracking, "status"));
            Assert.Equal("Su solicitud fue aprobada.",
                await GetStringProperty(answeredTracking, "providerResponse"));

            HttpResponseMessage statusChange = await adminClient.PutAsJsonAsync(
                $"/api/Complaints/{complaintId}/status", new { status = "Pending" });
            Assert.Equal(HttpStatusCode.NoContent, statusChange.StatusCode);
        }

        HttpResponseMessage reopenedTracking = await publicClient.GetAsync(
            $"/api/Complaints/track?code={Uri.EscapeDataString(code)}&documentNumber={documentNumber}");
        Assert.Equal(HttpStatusCode.OK, reopenedTracking.StatusCode);
        Assert.Equal("Pending", await GetStringProperty(reopenedTracking, "status"));
        Assert.Equal(3, factory.EmailSender.Messages.Count);
    }

    private async Task<(HttpClient Client, int ComplaintId)> CreateAdminClientAndGetComplaintId(string code)
    {
        string email = $"complaint-admin-{Guid.NewGuid():N}@delasur.local";
        const string password = "integration-password";
        await factory.CreateUserAsync(email, password, UserRole.Admin);
        HttpClient client = factory.CreateClient();
        HttpResponseMessage login = await client.PostAsJsonAsync(
            "/api/users/login", new { email, password });
        login.EnsureSuccessStatusCode();
        string accessToken = await GetStringProperty(login, "accessToken");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        HttpResponseMessage complaints = await client.GetAsync(
            $"/api/Complaints?search={Uri.EscapeDataString(code)}");
        complaints.EnsureSuccessStatusCode();
        using var json = JsonDocument.Parse(await complaints.Content.ReadAsStringAsync());
        int id = json.RootElement.GetProperty("items")[0].GetProperty("id").GetInt32();
        return (client, id);
    }

    private static async Task<string> GetStringProperty(HttpResponseMessage response, string property)
    {
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return json.RootElement.GetProperty(property).GetString()!;
    }
}
