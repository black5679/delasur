using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using DeLaSur.Domain.Products;
using DeLaSur.Domain.RawMaterials;
using DeLaSur.Domain.Users;
using DeLaSur.Infrastructure.Database;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace DeLaSur.Api.IntegrationTests;

public sealed class ProductEndpointTests(ApiWebApplicationFactory factory)
    : IClassFixture<ApiWebApplicationFactory>
{
    [Fact]
    public async Task Create_without_images_does_not_throw_unhandled_exception()
    {
        using HttpClient client = await CreateOperatorClient();
        (int productTypeId, int slotTypeId, int itemId) = await CreateProductReferences();
        string payload = $$"""
            {
              "name": "Producto de prueba",
              "sku": "TEST-{{Guid.NewGuid():N}}",
              "productTypeId": {{productTypeId}},
              "collection": null,
              "subtype": null,
              "gemConfiguration": "None",
              "description": null,
              "materials": [{
                "itemId": {{itemId}},
                "quantity": 1,
                "slotTypeId": {{slotTypeId}},
                "slotName": "Metal principal",
                "estimatedWeight": 1,
                "weightUnit": "Gram",
                "wastePercentage": 0,
                "isRequired": true,
                "position": null,
                "shape": null,
                "length": null,
                "width": null
              }]
            }
            """;
        using var product = new StringContent(payload, Encoding.UTF8, "application/json");
        using var form = new MultipartFormDataContent();
        form.Add(product, "product");

        HttpResponseMessage response = await client.PostAsync("/api/Products", form);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    private async Task<(int ProductTypeId, int SlotTypeId, int ItemId)> CreateProductReferences()
    {
        using IServiceScope scope = factory.Services.CreateScope();
        ApplicationDbContext context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        string suffix = Guid.NewGuid().ToString("N");
        var color = new Color($"COLOR-{suffix}", "Dorado", "#D4AF37");
        var subcategory = new MetalSubcategory(1, $"METAL-{suffix}", "Oro");
        context.AddRange(color, subcategory);
        await context.SaveChangesAsync();
        var purity = new Purity(subcategory.Id, $"18K-{suffix}", "18 quilates");
        context.Add(purity);
        await context.SaveChangesAsync();
        var metal = new Metal(color.Id, purity.Id, subcategory.Id, $"Oro {suffix}", null);
        var productType = new ProductType($"TYPE-{suffix}", "Cadena");
        var slotType = new SlotType($"SLOT-{suffix}", "Metal principal", "Metal");
        context.AddRange(metal, productType, slotType);
        await context.SaveChangesAsync();
        return (productType.Id, slotType.Id, metal.ItemId);
    }

    private async Task<HttpClient> CreateOperatorClient()
    {
        string email = $"product-{Guid.NewGuid():N}@delasur.local";
        const string password = "integration-password";
        await factory.CreateUserAsync(email, password, UserRole.Operator);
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
