using System.Diagnostics.CodeAnalysis;
using DeLaSur.Application.Catalog.Get;
using DeLaSur.Domain.Catalog;
using DeLaSur.Domain.Inventory;
using DeLaSur.Domain.Pricing;
using DeLaSur.Domain.Products;
using DeLaSur.Domain.RawMaterials;
using DeLaSur.Infrastructure.Database;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DeLaSur.Application.Tests;

[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable", Justification = "xUnit disposes the fixture through IAsyncLifetime.")]
public sealed class GetCatalogQueryHandlerTests : IAsyncLifetime
{
    private readonly SqliteApplicationDbContextFactory database = new();

    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync().AsTask();

    [Fact]
    public async Task Catalog_returns_available_stock_with_configured_price()
    {
        await using ApplicationDbContext context = database.CreateContext();
        ItemStock stock = await CreateStockAsync(context);
        context.ItemStockPrices.Add(new ItemStockPrice(stock.Id, 118m, "PEN"));
        await context.SaveChangesAsync();

        GetCatalogQueryHandler handler = new(context);
        Result<IReadOnlyList<GetCatalogResponse>> result = await handler.Handle(new GetCatalogQuery(), default);

        GetCatalogResponse item = Assert.Single(result.Value);
        Assert.True(result.IsSuccess);
        Assert.Equal(stock.Id, item.ItemStockId);
        Assert.Equal("Amethyst", item.Name);
        Assert.Equal(5, item.AvailableQuantity);
        Assert.Equal(118m, item.Price);
        Assert.Equal("PEN", item.Currency);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public async Task Catalog_excludes_stock_when_item_or_vault_is_inactive(
        bool itemIsActive, bool vaultIsActive)
    {
        await using ApplicationDbContext context = database.CreateContext();
        ItemStock stock = await CreateStockAsync(context);
        Item item = await context.Items.SingleAsync(x => x.Id == stock.ItemId);
        Vault vault = await context.Vaults.SingleAsync(x => x.Id == stock.VaultId);
        context.ItemStockPrices.Add(new ItemStockPrice(stock.Id, 118m, "PEN"));
        item.IsActive = itemIsActive;
        vault.IsActive = vaultIsActive;
        await context.SaveChangesAsync();

        Result<IReadOnlyList<GetCatalogResponse>> result =
            await new GetCatalogQueryHandler(context).Handle(new GetCatalogQuery(), default);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value);
    }

    [Theory]
    [InlineData("general")]
    [InlineData("product")]
    [InlineData("gem")]
    public async Task Catalog_only_lists_variants_with_positive_prices(string catalog)
    {
        await using ApplicationDbContext context = database.CreateContext();
        ItemStock unpriced = await CreateStockAsync(context, catalog);
        var zero = new ItemStock(unpriced.ItemId, unpriced.VaultId, "Zero", 1, 1, 1, 1, 5);
        var negative = new ItemStock(unpriced.ItemId, unpriced.VaultId, "Negative", 2, 2, 2, 2, 5);
        var priced = new ItemStock(unpriced.ItemId, unpriced.VaultId, "Priced", 3, 3, 3, 3, 5);
        context.ItemStocks.AddRange(zero, negative, priced);
        await context.SaveChangesAsync();
        context.ItemStockPrices.AddRange(new ItemStockPrice(zero.Id, 0m, "PEN"),
            new ItemStockPrice(negative.Id, -1m, "PEN"), new ItemStockPrice(priced.Id, 118m, "PEN"));
        await context.SaveChangesAsync();

        Result<IReadOnlyList<GetCatalogResponse>> result = catalog switch
        {
            "product" => await new GetProductCatalogQueryHandler(context).Handle(new(), default),
            "gem" => await new GetGemCatalogQueryHandler(context).Handle(new(), default),
            _ => await new GetCatalogQueryHandler(context).Handle(new(), default)
        };

        Assert.True(result.IsSuccess);
        GetCatalogResponse visible = Assert.Single(result.Value);
        Assert.Equal(priced.Id, visible.ItemStockId);
        Assert.Equal(118m, visible.Price);
    }

    private static async Task<ItemStock> CreateStockAsync(ApplicationDbContext context, string catalog = "general")
    {
        var item = new Item("Amethyst", "Violet gem");
        if (catalog == "gem")
        {
            var clarity = new Clarity("VS", "VS");
            var color = new Color("D", "D", "#ffffff");
            var cut = new Cut("ROUND", "Round");
            var subcategory = new GemSubcategory(1, "DIA", "Diamond");
            context.AddRange(clarity, color, cut, subcategory);
            await context.SaveChangesAsync();
            var gem = new Gem(clarity.Id, color.Id, cut.Id, subcategory.Id, "Amethyst", "Violet gem") { IsActive = true };
            context.Gems.Add(gem);
            item = gem.Item!;
        }
        var vaultType = new VaultType("MAIN", "Main vault");
        context.Items.Add(item);
        context.Set<VaultType>().Add(vaultType);
        await context.SaveChangesAsync();

        if (catalog == "product")
        {
            var productType = new ProductType("RING", "Anillo");
            context.ProductTypes.Add(productType);
            await context.SaveChangesAsync();
            context.Products.Add(new Product(item.Id, productType.Id, "SKU-PRICE", null, null, "None"));
        }
        var vault = new Vault(vaultType.Id, "Main vault");
        context.Vaults.Add(vault);
        await context.SaveChangesAsync();
        var stock = new ItemStock(item.Id, vault.Id, "Amethyst", 10, 8, 5, 1.75m, 5);
        context.ItemStocks.Add(stock);
        await context.SaveChangesAsync();
        return stock;
    }
}


