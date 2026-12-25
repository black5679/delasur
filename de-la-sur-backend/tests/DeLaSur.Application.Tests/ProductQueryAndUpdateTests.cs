using System.Diagnostics.CodeAnalysis;
using DeLaSur.Application.Products;
using DeLaSur.Domain.Catalog;
using DeLaSur.Domain.Products;
using DeLaSur.Infrastructure.Database;
using DeLaSur.SharedKernel;
using Xunit;

namespace DeLaSur.Application.Tests;

[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable",
    Justification = "xUnit disposes the fixture through IAsyncLifetime.")]
public sealed class ProductQueryAndUpdateTests : IAsyncLifetime
{
    private readonly SqliteApplicationDbContextFactory database = new();

    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync().AsTask();

    [Fact]
    public async Task Empty_product_list_is_returned_successfully()
    {
        await using ApplicationDbContext context = database.CreateContext();

        Result<IReadOnlyList<ProductResponse>> result =
            await new GetProductsQueryHandler(context).Handle(new GetProductsQuery(), default);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value);
    }

    [Fact]
    public async Task Product_list_is_ordered_and_contains_product_type_name()
    {
        await using ApplicationDbContext context = database.CreateContext();
        var productType = new ProductType("RING-LIST", "Anillo");
        var firstItem = new Item("Zafiro", null);
        var secondItem = new Item("Anillo", null);
        context.AddRange(productType, firstItem, secondItem);
        await context.SaveChangesAsync();
        context.Products.AddRange(
            new Product(firstItem.Id, productType.Id, "SKU-Z", null, null, "None"),
            new Product(secondItem.Id, productType.Id, "SKU-A", null, null, "None"));
        await context.SaveChangesAsync();

        Result<IReadOnlyList<ProductResponse>> result =
            await new GetProductsQueryHandler(context).Handle(new GetProductsQuery(), default);

        Assert.True(result.IsSuccess);
        Assert.Equal(["Anillo", "Zafiro"], result.Value.Select(x => x.Name));
        Assert.All(result.Value, product => Assert.Equal("Anillo", product.ProductTypeName));
    }

    [Fact]
    public async Task Product_detail_returns_not_found_for_unknown_id()
    {
        await using ApplicationDbContext context = database.CreateContext();

        Result<ProductResponse> result =
            await new GetProductByIdQueryHandler(context).Handle(new GetProductByIdQuery(999), default);

        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.NotFound(999), result.Error);
    }

    [Fact]
    public async Task Update_returns_not_found_for_unknown_product()
    {
        await using ApplicationDbContext context = database.CreateContext();
        var command = new UpdateProductCommand(
            999, "Producto", "SKU-999", 1, null, null, "None", null, true, []);

        Result result = await new UpdateProductCommandHandler(context).Handle(command, default);

        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.NotFound(999), result.Error);
    }
}
