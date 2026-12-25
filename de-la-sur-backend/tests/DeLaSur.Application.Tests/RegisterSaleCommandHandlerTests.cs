using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Sales.Register;
using DeLaSur.Domain.Billing;
using DeLaSur.Domain.Catalog;
using DeLaSur.Domain.Inventory;
using DeLaSur.Domain.Pricing;
using DeLaSur.Domain.Sales;
using DeLaSur.Infrastructure.Database;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.CodeAnalysis;
using Xunit;

namespace DeLaSur.Application.Tests;

[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable", Justification = "xUnit disposes the fixture through IAsyncLifetime.")]
public sealed class RegisterSaleCommandHandlerTests : IAsyncLifetime
{
    private readonly SqliteApplicationDbContextFactory database = new();

    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync().AsTask();

    [Fact]
    public async Task Sale_decreases_stock_and_persists_totals()
    {
        await using ApplicationDbContext context = database.CreateContext();
        ItemStock stock = await CreateStockAsync(context, 5);
        context.ItemStockPrices.Add(new ItemStockPrice(stock.Id, 118m, "PEN"));
        await context.SaveChangesAsync();
        var handler = new RegisterSaleCommandHandler(context, new TestDateTimeProvider());

        Result<RegisterSaleResponse> result = await handler.Handle(
            new RegisterSaleCommand(ElectronicInvoiceType.Invoice, "F001", 1, "20123456789", "Customer S.A.C.", [new RegisterSaleItemCommand(stock.Id, 2)]),
            default);

        Assert.True(result.IsSuccess);
        Assert.Equal(236m, result.Value.Total);
        Assert.Equal(200m, result.Value.Subtotal);
        Assert.Equal(36m, result.Value.TaxTotal);
        Assert.Equal(ElectronicInvoiceStatusCode.Pending, result.Value.InvoiceStatus);
        Assert.Equal(3, await context.ItemStocks.Where(item => item.Id == stock.Id).Select(item => item.Stock).SingleAsync());
        Assert.Single(await context.Sales.Include(sale => sale.Items).ToListAsync());
        Assert.Single(await context.ElectronicInvoices.Where(invoice => invoice.StatusId == ElectronicInvoice.GetStatusId(ElectronicInvoiceStatusCode.Pending)).ToListAsync());
    }

    [Fact]
    public async Task Sale_with_insufficient_stock_is_rejected_without_changing_inventory()
    {
        await using ApplicationDbContext context = database.CreateContext();
        ItemStock stock = await CreateStockAsync(context, 1);
        var handler = new RegisterSaleCommandHandler(context, new TestDateTimeProvider());

        Result<RegisterSaleResponse> result = await handler.Handle(
            new RegisterSaleCommand(ElectronicInvoiceType.Invoice, "F001", 1, "20123456789", "Customer S.A.C.", [new RegisterSaleItemCommand(stock.Id, 2)]),
            default);

        Assert.True(result.IsFailure);
        Assert.Equal(SaleErrors.InsufficientStock(stock.Id), result.Error);
        Assert.Equal(1, await context.ItemStocks.Where(item => item.Id == stock.Id).Select(item => item.Stock).SingleAsync());
        Assert.Empty(await context.Sales.ToListAsync());
    }

    [Fact]
    public async Task Automatic_invoice_numbers_are_consecutive_for_the_same_series()
    {
        await using ApplicationDbContext context = database.CreateContext();
        ItemStock stock = await CreateStockAsync(context, 5);
        context.ItemStockPrices.Add(new ItemStockPrice(stock.Id, 118m, "PEN"));
        await context.SaveChangesAsync();
        var handler = new RegisterSaleCommandHandler(context, new TestDateTimeProvider());

        Result<RegisterSaleResponse> first = await handler.Handle(
            new RegisterSaleCommand(ElectronicInvoiceType.Receipt, "B009", 0, "76543210", "Cliente 1",
                [new RegisterSaleItemCommand(stock.Id, 1)], "PAY-1"), default);
        Result<RegisterSaleResponse> second = await handler.Handle(
            new RegisterSaleCommand(ElectronicInvoiceType.Receipt, "B009", 0, "87654321", "Cliente 2",
                [new RegisterSaleItemCommand(stock.Id, 1)], "PAY-2"), default);

        Assert.True(first.IsSuccess);
        Assert.True(second.IsSuccess);
        Assert.Equal([1, 2], await context.ElectronicInvoices.Where(invoice => invoice.Series == "B009")
            .OrderBy(invoice => invoice.Number).Select(invoice => invoice.Number).ToListAsync());
        Assert.Equal(2, await context.Sales.CountAsync());
        Assert.Equal(3, await context.ItemStocks.Where(item => item.Id == stock.Id)
            .Select(item => item.Stock).SingleAsync());
    }

    private static async Task<ItemStock> CreateStockAsync(ApplicationDbContext context, int quantity)
    {
        var item = new Item("Gem", null);
        var vaultType = new VaultType("MAIN", "Main vault");
        context.Items.Add(item);
        context.Set<VaultType>().Add(vaultType);
        await context.SaveChangesAsync();

        var vault = new Vault(vaultType.Id, "Main vault");
        context.Vaults.Add(vault);
        await context.SaveChangesAsync();

        var stock = new ItemStock(item.Id, vault.Id, "Gem", 1, 1, 1, 1, quantity);
        context.ItemStocks.Add(stock);
        await context.SaveChangesAsync();
        return stock;
    }

    private sealed class TestDateTimeProvider : IDateTimeProvider
    {
        public DateTime UtcNow => new(2026, 7, 18, 0, 0, 0, DateTimeKind.Utc);
    }
}







