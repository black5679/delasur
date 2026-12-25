using DeLaSur.Application.Manufacturing.Common;
using DeLaSur.Application.Manufacturing.Confirm;
using DeLaSur.Application.Manufacturing.Create;
using DeLaSur.Application.Manufacturing.Get;
using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Products;
using DeLaSur.Domain.Catalog;
using DeLaSur.Domain.Inventory;
using DeLaSur.Domain.Products;
using DeLaSur.Domain.RawMaterials;
using DeLaSur.Infrastructure.Database;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.CodeAnalysis;
using Xunit;

namespace DeLaSur.Application.Tests;

[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable", Justification = "xUnit disposes the fixture through IAsyncLifetime.")]
public sealed class ManufacturingTests : IAsyncLifetime
{
    private readonly SqliteApplicationDbContextFactory database = new();
    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync().AsTask();

    [Fact]
    public async Task Empty_manufacturing_list_should_be_returned_without_translation_errors()
    {
        await using ApplicationDbContext context = database.CreateContext();
        Result<PagedResponse<ManufacturingOrderResponse>> result = await new GetManufacturingOrdersQueryHandler(context).Handle(new(), default);
        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value.Items);
    }

    [Fact]
    public async Task Confirmation_should_consume_material_and_add_finished_product()
    {
        await using ApplicationDbContext context = database.CreateContext();
        var rawType = new VaultType("RAW", "Raw"); var finishedType = new VaultType("FINISHED", "Finished");
        var clarity = new Clarity("VS", "VS");
        var color = new Color("D", "D", "#ffffff"); var cut = new Cut("ROUND", "Round");
        context.VaultTypes.AddRange(rawType, finishedType);
        context.Set<Clarity>().Add(clarity); context.Set<Color>().Add(color); context.Set<Cut>().Add(cut);
        await context.SaveChangesAsync();
        var subcategory = new GemSubcategory(1, "DIA", "Diamond"); context.Set<GemSubcategory>().Add(subcategory); await context.SaveChangesAsync();
        var gem = new Gem(clarity.Id, color.Id, cut.Id, subcategory.Id, "Diamond", null);
        context.Gems.Add(gem);
        await context.SaveChangesAsync();
        Item rawItem = gem.Item!;
        var rawVault = new Vault(rawType.Id, "Raw vault"); var finishedVault = new Vault(finishedType.Id, "Finished vault");
        context.Vaults.AddRange(rawVault, finishedVault);
        var productType = new ProductType("GENERAL", "General");
        context.ProductTypes.Add(productType);
        await context.SaveChangesAsync();
        context.ProductSubtypes.Add(new ProductSubtype(productType.Id, "Solitario", "Solitario", 1));
        await context.SaveChangesAsync();
        var slotType = new SlotType("CENTER_GEM", "Gema central", "Gem");
        context.SlotTypes.Add(slotType);
        await context.SaveChangesAsync();
        Result<int> productCreated = await new CreateProductCommandHandler(context)
            .Handle(new(
                "Diamond ring", "RING-001", productType.Id, null, "Solitario",
                "Center", null,
                [new(rawItem.Id, 3, slotType.Id, "Gema central", 1, "Carat", 0,
                    true, "Centro", "Redonda", 5.2m, 5.2m)]), default);
        Product product = await context.Products.Include(x => x.Item)
            .SingleAsync(x => x.Id == productCreated.Value);
        Assert.Equal("Diamond ring", product.Item!.Name);
        var rawStock = new ItemStock(rawItem.Id, rawVault.Id, "Diamond", 1, 1, 1, 1, 10);
        context.ItemStocks.AddRange(rawStock,
            new ItemStock(product.ItemId, finishedVault.Id, "Diamond × 3", 0, 0, 0, 0, 0));
        await context.SaveChangesAsync();
        Result<int> created = await new CreateManufacturingOrderCommandHandler(context).Handle(new(product.Id, finishedVault.Id, 2, null, [new(rawStock.Id, 6)]), default);
        Result confirmed = await new ConfirmManufacturingOrderCommandHandler(context, new TestDateTimeProvider()).Handle(new(created.Value), default);
        await context.Entry(rawStock).ReloadAsync();
        ItemStock output = await context.ItemStocks.SingleAsync(x => x.ItemId == product.ItemId);
        Assert.True(confirmed.IsSuccess); Assert.Equal(4, rawStock.Stock); Assert.Equal(2, output.Stock);
    }

    private sealed class TestDateTimeProvider : IDateTimeProvider
    { public DateTime UtcNow => new(2026, 7, 20, 0, 0, 0, DateTimeKind.Utc); }
}
