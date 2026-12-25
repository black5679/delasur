using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Inventory.RegisterOrUpdate;
using DeLaSur.Application.Receiving.Register;
using DeLaSur.Application.Receiving.Get;
using DeLaSur.Domain.Catalog;
using DeLaSur.Domain.Inventory;
using DeLaSur.Domain.Purchasing;
using DeLaSur.Domain.Suppliers;
using DeLaSur.Domain.Receiving;
using DeLaSur.Infrastructure.Database;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.CodeAnalysis;
using Xunit;

namespace DeLaSur.Application.Tests;

[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable", Justification = "xUnit disposes the fixture through IAsyncLifetime.")]
public sealed class RegisterGoodsReceiptCommandHandlerTests : IAsyncLifetime
{
    private readonly SqliteApplicationDbContextFactory database = new();

    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync().AsTask();

    [Fact]
    public async Task Variants_receive_independently_in_the_same_vault_until_fully_received()
    {
        await using ApplicationDbContext context = database.CreateContext();
        Purchase purchase = await CreatePurchaseAsync(context, 2);
        PurchaseItem first = purchase.Items.Single();
        purchase.AddItem(first.ItemId, first.Name, 2, 1, 1, 1, 3, 20);
        await context.SaveChangesAsync();
        PurchaseItem second = purchase.Items.Single(item => item.Length == 2);
        Vault vault = await CreateVaultAsync(context);
        RegisterGoodsReceiptCommandHandler handler = CreateHandler(context);
        var partial = new RegisterGoodsReceiptCommand(purchase.Id,
            [new(first.ItemId, vault.Id, 1, 10, first.Id), new(second.ItemId, vault.Id, 1, 20, second.Id)]);
        Assert.True((await new RegisterGoodsReceiptCommandValidator().ValidateAsync(partial)).IsValid);
        Assert.True((await handler.Handle(partial, default)).IsSuccess);
        Assert.Equal("Confirmed", purchase.Status);

        PendingPurchaseResponse pending = Assert.Single((await new GetPendingPurchasesQueryHandler(context)
            .Handle(new GetPendingPurchasesQuery(), default)).Value);
        Assert.Equal(1, pending.Items.Single(item => item.PurchaseItemId == first.Id).PendingQuantity);
        Assert.Equal(2, pending.Items.Single(item => item.PurchaseItemId == second.Id).PendingQuantity);

        // The second variant's remaining quantity cannot cover an over-receipt of the first.
        Result excess = await handler.Handle(new(purchase.Id, [new(first.ItemId, vault.Id, 2, 10, first.Id)]), default);
        Assert.True(excess.IsFailure);
        Assert.Equal(1, await context.GoodsReceipts.CountAsync());

        Result completed = await handler.Handle(new(purchase.Id,
            [new(first.ItemId, vault.Id, 1, 10, first.Id), new(second.ItemId, vault.Id, 2, 20, second.Id)]), default);
        Assert.True(completed.IsSuccess);
        context.ChangeTracker.Clear();
        Assert.Equal("Received", (await context.Purchases.SingleAsync()).Status);
        Assert.Equal(2, await context.ItemStocks.CountAsync());
        Assert.Equal(2, (await context.ItemStocks.SingleAsync(stock => stock.Length == 1)).Stock);
        Assert.Equal(3, (await context.ItemStocks.SingleAsync(stock => stock.Length == 2)).Stock);
        Assert.Empty((await new GetPendingPurchasesQueryHandler(context).Handle(new GetPendingPurchasesQuery(), default)).Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(999)]
    public async Task Ambiguous_or_unknown_purchase_line_is_rejected_without_changing_stock(int? purchaseItemId)
    {
        await using ApplicationDbContext context = database.CreateContext();
        Purchase purchase = await CreatePurchaseAsync(context, 2);
        PurchaseItem first = purchase.Items.Single();
        purchase.AddItem(first.ItemId, first.Name, 2, 1, 1, 1, 3, 10);
        await context.SaveChangesAsync();
        Vault vault = await CreateVaultAsync(context);

        Result result = await CreateHandler(context).Handle(new(purchase.Id,
            [new(first.ItemId, vault.Id, 1, 10, purchaseItemId)]), default);

        Assert.True(result.IsFailure);
        Assert.Empty(await context.ItemStocks.ToListAsync());
        Assert.Empty(await context.GoodsReceipts.ToListAsync());
    }

    [Fact]
    public async Task Pending_quantities_match_historical_receipts_by_variant()
    {
        await using ApplicationDbContext context = database.CreateContext();
        Purchase purchase = await CreatePurchaseAsync(context, 2);
        PurchaseItem first = purchase.Items.Single();
        purchase.AddItem(first.ItemId, first.Name, 2, 1, 1, 1, 3, 10);
        var receipt = new GoodsReceipt(purchase.Id, DateTime.UtcNow);
        receipt.AddItem(first.ItemId, first.Name, 1, 1, 1, 1, 1, 10);
        context.GoodsReceipts.Add(receipt);
        await context.SaveChangesAsync();

        Result<IReadOnlyList<PendingPurchaseResponse>> result = await new GetPendingPurchasesQueryHandler(context)
            .Handle(new GetPendingPurchasesQuery(), default);

        Assert.Equal([1, 3], Assert.Single(result.Value).Items.Select(x => x.PendingQuantity).Order().ToArray());
    }

    [Fact]
    public async Task Receipt_with_unknown_vault_is_rejected()
    {
        await using ApplicationDbContext context = database.CreateContext();
        Purchase purchase = await CreatePurchaseAsync(context, 2);
        RegisterGoodsReceiptCommandHandler handler = CreateHandler(context);

        Result result = await handler.Handle(
            new RegisterGoodsReceiptCommand(purchase.Id, [new RegisterGoodsReceiptItemCommand(1, 999, 1, 10)]),
            default);

        Assert.True(result.IsFailure);
        Assert.Equal(GoodsReceiptErrors.InvalidRequest(), result.Error);
    }

    [Fact]
    public async Task Receipt_quantity_cannot_exceed_purchased_quantity()
    {
        await using ApplicationDbContext context = database.CreateContext();
        Purchase purchase = await CreatePurchaseAsync(context, 2);
        Vault vault = await CreateVaultAsync(context);
        RegisterGoodsReceiptCommandHandler handler = CreateHandler(context);

        Result result = await handler.Handle(
            new RegisterGoodsReceiptCommand(purchase.Id, [new RegisterGoodsReceiptItemCommand(1, vault.Id, 3, 10)]),
            default);

        Assert.True(result.IsFailure);
        Assert.Equal(GoodsReceiptErrors.InvalidRequest(), result.Error);
    }

    [Fact]
    public async Task Receipt_can_split_an_item_between_multiple_vaults()
    {
        await using ApplicationDbContext context = database.CreateContext();
        Purchase purchase = await CreatePurchaseAsync(context, 5);
        Vault firstVault = await CreateVaultAsync(context, "MAIN", "Main vault");
        Vault secondVault = await CreateVaultAsync(context, "SECONDARY", "Secondary vault");
        RegisterGoodsReceiptCommandHandler handler = CreateHandler(context);

        Result result = await handler.Handle(new RegisterGoodsReceiptCommand(purchase.Id,
            [new(1, firstVault.Id, 2, 10), new(1, secondVault.Id, 3, 10)]), default);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, await context.ItemStocks.CountAsync());
        Assert.Equal(5, await context.ItemStocks.SumAsync(stock => stock.Stock));
        Assert.Equal("Received", purchase.Status);
    }

    [Fact]
    public async Task Split_receipt_quantity_cannot_exceed_purchased_quantity()
    {
        await using ApplicationDbContext context = database.CreateContext();
        Purchase purchase = await CreatePurchaseAsync(context, 3);
        Vault firstVault = await CreateVaultAsync(context, "MAIN", "Main vault");
        Vault secondVault = await CreateVaultAsync(context, "SECONDARY", "Secondary vault");
        RegisterGoodsReceiptCommandHandler handler = CreateHandler(context);

        Result result = await handler.Handle(new RegisterGoodsReceiptCommand(purchase.Id,
            [new(1, firstVault.Id, 2, 10), new(1, secondVault.Id, 2, 10)]), default);

        Assert.True(result.IsFailure);
        Assert.Empty(context.ItemStocks);
    }
    private static RegisterGoodsReceiptCommandHandler CreateHandler(ApplicationDbContext context)
    {
        ICommandHandler<RegisterOrUpdateInventoryCommand> inventoryHandler =
            new RegisterOrUpdateInventoryCommandHandler(context);

        return new RegisterGoodsReceiptCommandHandler(context, new TestDateTimeProvider(), inventoryHandler);
    }

    private static async Task<Purchase> CreatePurchaseAsync(ApplicationDbContext context, int quantity)
    {
        var item = new Item("Gem", null);
        context.Items.Add(item);
        await context.SaveChangesAsync();

        var supplier = new Supplier("Test supplier", "RUC", Guid.NewGuid().ToString("N"), null, null, null, null, null);
        context.Suppliers.Add(supplier);
        await context.SaveChangesAsync();
        var purchase = new Purchase(supplier.Id, DateTime.UtcNow, "Factura", "F001-1", "PEN", 1,
            "Cash", null, null, "Confirmed", null, 0, 0, 0);
        purchase.AddItem(item.Id, item.Name, 1, 1, 1, 1, quantity, 10);
        context.Purchases.Add(purchase);
        await context.SaveChangesAsync();

        return purchase;
    }

    private static Task<Vault> CreateVaultAsync(ApplicationDbContext context) =>
        CreateVaultAsync(context, "MAIN", "Main vault");

    private static async Task<Vault> CreateVaultAsync(ApplicationDbContext context, string code, string name)
    {
        var vaultType = new VaultType(code, name);
        context.Set<VaultType>().Add(vaultType);
        await context.SaveChangesAsync();

        var vault = new Vault(vaultType.Id, name);
        context.Vaults.Add(vault);
        await context.SaveChangesAsync();

        return vault;
    }

    private sealed class TestDateTimeProvider : IDateTimeProvider
    {
        public DateTime UtcNow => new(2026, 7, 18, 0, 0, 0, DateTimeKind.Utc);
    }
}
