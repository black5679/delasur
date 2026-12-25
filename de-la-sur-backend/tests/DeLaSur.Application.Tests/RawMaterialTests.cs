using DeLaSur.Application.RawMaterials.RegisterGem;
using DeLaSur.Application.RawMaterials.RegisterMetal;
using DeLaSur.Domain.RawMaterials;
using DeLaSur.Domain.Inventory;
using DeLaSur.Application.RawMaterials.Get;
using DeLaSur.Infrastructure.Database;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Xunit;
using System.Diagnostics.CodeAnalysis;

namespace DeLaSur.Application.Tests;

[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable", Justification = "xUnit disposes the fixture through IAsyncLifetime.")]
public sealed class RawMaterialTests : IAsyncLifetime
{
    private readonly SqliteApplicationDbContextFactory database = new();

    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync().AsTask();

    [Fact]
    public async Task Register_gem_creates_item_and_gem()
    {
        await using ApplicationDbContext context = database.CreateContext();
        var clarity = new Clarity("VVS", "VVS");
        var color = new Color("D", "Incoloro", "#FFFFFF");
        var cut = new Cut("ROUND", "Redondo");
        context.AddRange(clarity, color, cut);
        await context.SaveChangesAsync();
        var subcategory = new GemSubcategory(1, "DIAMOND", "Diamantes");
        context.Add(subcategory);
        await context.SaveChangesAsync();
        var handler = new RegisterGemCommandHandler(context);

        Result<int> result = await handler.Handle(new RegisterGemCommand(
            clarity.Id, color.Id, cut.Id, subcategory.Id, "Diamante VVS", "Gema de prueba"), default);

        Assert.True(result.IsSuccess);
        Assert.Equal("Diamantes · Incoloro · VVS · Redondo",
            (await context.Gems.Include(gem => gem.Item).SingleAsync()).Item!.Name);
    }

    [Fact]
    public async Task Distribution_distinguishes_variants_in_the_same_vault()
    {
        await using ApplicationDbContext context = database.CreateContext();
        var clarity = new Clarity("VS1", "VS1");
        var color = new Color("GREEN", "Verde", "#008000");
        var cut = new Cut("PRINCESS", "Princesa");
        var subcategory = new GemSubcategory(1, "EMERALD", "Esmeralda");
        var vaultType = new VaultType("RAW", "Materias primas");
        context.AddRange(clarity, color, cut, subcategory, vaultType);
        await context.SaveChangesAsync();
        var gem = new Gem(clarity.Id, color.Id, cut.Id, subcategory.Id, "Esmeralda", null);
        var vault = new Vault(vaultType.Id, "Bóveda de materias primas");
        context.AddRange(gem, vault);
        await context.SaveChangesAsync();
        var first = new ItemStock(gem.ItemId, vault.Id, "Esmeralda", 6, 4, 3, 0.8m, 10);
        var second = new ItemStock(gem.ItemId, vault.Id, "Esmeralda", 4, 5, 4, 40m, 5);
        context.ItemStocks.AddRange(first, second);
        await context.SaveChangesAsync();

        Result<IReadOnlyList<RawMaterialResponse>> result = await new GetRawMaterialsQueryHandler(context).Handle(new(), default);
        RawMaterialResponse material = Assert.Single(result.Value);
        Assert.Equal(15, material.TotalStock);
        Assert.Equal(2, material.Stocks.Count);
        RawMaterialStockResponse variant = Assert.Single(material.Stocks, stock => stock.ItemStockId == first.Id);
        Assert.Equal(vault.Id, variant.VaultId);
        Assert.Equal(6m, variant.Length);
        Assert.Equal(4m, variant.Width);
        Assert.Equal(3m, variant.Height);
        Assert.Equal(0.8m, variant.Carat);
        Assert.Equal(10, variant.Quantity);
        Assert.Contains(material.Stocks, stock => stock.ItemStockId == second.Id && stock.Carat == 40m && stock.Quantity == 5);
    }

    [Fact]
    public async Task Register_metal_creates_item_and_metal()
    {
        await using ApplicationDbContext context = database.CreateContext();
        var color = new Color("YELLOW", "Amarillo", "#D4AF37");
        context.Add(color);
        await context.SaveChangesAsync();
        var subcategory = new MetalSubcategory(1, "GOLD", "Oro");
        context.Add(subcategory);
        await context.SaveChangesAsync();
        var purity = new Purity(subcategory.Id, "18K", "Oro 18 quilates");
        context.Add(purity);
        await context.SaveChangesAsync();
        var handler = new RegisterMetalCommandHandler(context);

        Result<int> result = await handler.Handle(new RegisterMetalCommand(
            color.Id, purity.Id, subcategory.Id, "Oro amarillo 18K", null), default);

        Assert.True(result.IsSuccess);
        Assert.Equal("Oro · Amarillo · 18K",
            (await context.Metals.Include(metal => metal.Item).SingleAsync()).Item!.Name);
    }
}
