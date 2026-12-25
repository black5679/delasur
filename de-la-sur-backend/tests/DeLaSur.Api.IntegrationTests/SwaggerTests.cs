using Microsoft.Extensions.DependencyInjection;
using Swashbuckle.AspNetCore.Swagger;
using Xunit;

namespace DeLaSur.Api.IntegrationTests;

public sealed class SwaggerTests(ApiWebApplicationFactory factory) : IClassFixture<ApiWebApplicationFactory>
{
    [Fact]
    public void Api_definition_includes_multipart_product_upload()
    {
        using IServiceScope scope = factory.Services.CreateScope();
        ISwaggerProvider provider = scope.ServiceProvider.GetRequiredService<ISwaggerProvider>();

        Assert.Contains("/api/Products/{id}/images", provider.GetSwagger("v1").Paths.Keys);
    }
}
