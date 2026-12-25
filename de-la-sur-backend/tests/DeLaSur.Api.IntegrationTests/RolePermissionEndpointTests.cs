using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using DeLaSur.Domain.Users;
using Xunit;

namespace DeLaSur.Api.IntegrationTests;

public sealed class RolePermissionEndpointTests(ApiWebApplicationFactory factory)
    : IClassFixture<ApiWebApplicationFactory>
{
    [Fact]
    public async Task Admin_can_access_admin_and_operational_modules()
    {
        using HttpClient client = await CreateRoleClient(UserRole.Admin);
        string[] paths =
        [
            "/api/Users",
            "/api/MasterData/complaint-statuses",
            "/api/RawMaterials/catalogs",
            "/api/Products"
        ];

        foreach (string path in paths)
        {
            HttpResponseMessage response = await client.GetAsync(path);
            Assert.True(response.IsSuccessStatusCode,
                $"Admin recibió {(int)response.StatusCode} en {path}.");
        }
    }

    [Fact]
    public async Task Operator_can_access_assigned_operational_modules()
    {
        using HttpClient client = await CreateRoleClient(UserRole.Operator);
        string[] paths =
        [
            "/api/Purchasing",
            "/api/Receiving/pending-purchases",
            "/api/RawMaterials",
            "/api/Sales",
            "/api/Billing/invoices",
            "/api/Pricing/item-stocks",
            "/api/Suppliers",
            "/api/Vaults",
            "/api/Products",
            "/api/Manufacturing",
            "/api/Complaints"
        ];

        foreach (string path in paths)
        {
            HttpResponseMessage response = await client.GetAsync(path);
            Assert.True(response.IsSuccessStatusCode,
                $"Operator recibió {(int)response.StatusCode} en {path}.");
        }
    }

    [Fact]
    public async Task Operator_cannot_access_admin_only_permissions()
    {
        using HttpClient client = await CreateRoleClient(UserRole.Operator);

        HttpResponseMessage users = await client.GetAsync("/api/Users");
        HttpResponseMessage masterData = await client.GetAsync("/api/MasterData/complaint-statuses");
        HttpResponseMessage rawMaterialCatalogs = await client.GetAsync("/api/RawMaterials/catalogs");
        HttpResponseMessage pricingWrite = await client.PutAsJsonAsync(
            "/api/Pricing/item-stocks", new { itemStockId = 1, amount = 100, currency = "PEN" });

        Assert.Equal(HttpStatusCode.Forbidden, users.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, masterData.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, rawMaterialCatalogs.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, pricingWrite.StatusCode);
    }

    private async Task<HttpClient> CreateRoleClient(UserRole role)
    {
        string email = $"{role}-{Guid.NewGuid():N}@delasur.local";
        const string password = "integration-password";
        await factory.CreateUserAsync(email, password, role);
        HttpClient client = factory.CreateClient();
        HttpResponseMessage login = await client.PostAsJsonAsync(
            "/api/users/login", new { email, password });
        login.EnsureSuccessStatusCode();
        using var json = JsonDocument.Parse(await login.Content.ReadAsStringAsync());
        string accessToken = json.RootElement.GetProperty("accessToken").GetString()!;
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        return client;
    }
}
