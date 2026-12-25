using System.Net;
using Xunit;

namespace DeLaSur.Api.IntegrationTests;

public sealed class AuthorizationEndpointTests(ApiWebApplicationFactory factory)
    : IClassFixture<ApiWebApplicationFactory>
{
    [Theory]
    [InlineData("/api/Complaints")]
    [InlineData("/api/Products")]
    [InlineData("/api/MasterData/complaint-statuses")]
    [InlineData("/api/users/me")]
    public async Task Protected_endpoint_rejects_anonymous_request(string path)
    {
        using HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync(path);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("/api/Complaints")]
    [InlineData("/api/Products")]
    [InlineData("/api/MasterData/complaint-statuses")]
    public async Task Permission_endpoint_rejects_authenticated_user_without_permission(string path)
    {
        using HttpClient client = factory.CreateAuthenticatedClient();

        HttpResponseMessage response = await client.GetAsync(path);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Complaint_tracking_is_public()
    {
        using HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync(
            "/api/Complaints/track?code=NOT-FOUND&documentNumber=12345678");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
