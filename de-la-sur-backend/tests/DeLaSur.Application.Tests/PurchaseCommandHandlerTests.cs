using System.Diagnostics.CodeAnalysis;
using DeLaSur.Application.Purchasing.Register;
using DeLaSur.Application.Purchasing.Confirm;
using DeLaSur.Application.Receiving.Get;
using DeLaSur.Application.Purchasing.Update;
using DeLaSur.Domain.Catalog;
using DeLaSur.Domain.Purchasing;
using DeLaSur.Domain.Receiving;
using DeLaSur.Domain.Suppliers;
using DeLaSur.Infrastructure.Database;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DeLaSur.Application.Tests;

[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable",
    Justification = "xUnit disposes the fixture through IAsyncLifetime.")]
public sealed class PurchaseCommandHandlerTests : IAsyncLifetime
{
    private readonly SqliteApplicationDbContextFactory database = new();

    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync().AsTask();

    [Theory]
    [InlineData("Pending")]
    [InlineData("Confirmed")]
    [InlineData("Cancelled")]
    public async Task New_purchase_is_pending_and_requires_confirmation_before_receiving(string requestedStatus)
    {
        await using ApplicationDbContext context = database.CreateContext();
        (Supplier supplier, Item item) = await CreateSupplierAndItem(context);
        RegisterPurchaseCommand command = CreateRegisterCommand(supplier.Id, item.Id) with { Status = requestedStatus };

        Result result = await new RegisterPurchaseCommandHandler(context).Handle(command, default);

        context.ChangeTracker.Clear();
        Purchase purchase = await context.Purchases.SingleAsync();
        Assert.True(result.IsSuccess);
        Assert.Equal("Pending", purchase.Status);
        var pending = new GetPendingPurchasesQueryHandler(context);
        Assert.Empty((await pending.Handle(new GetPendingPurchasesQuery(), default)).Value);

        Assert.True((await new ConfirmPurchaseCommandHandler(context)
            .Handle(new ConfirmPurchaseCommand(purchase.Id), default)).IsSuccess);
        Assert.Equal(purchase.Id, Assert.Single((await pending.Handle(new GetPendingPurchasesQuery(), default)).Value).Id);
    }

    [Fact]
    public async Task Register_creates_purchase_with_items_and_totals()
    {
        await using ApplicationDbContext context = database.CreateContext();
        (Supplier supplier, Item item) = await CreateSupplierAndItem(context);
        RegisterPurchaseCommand command = CreateRegisterCommand(supplier.Id, item.Id);

        Result result = await new RegisterPurchaseCommandHandler(context).Handle(command, default);

        context.ChangeTracker.Clear();
        Purchase purchase = await context.Purchases.Include(x => x.Items).SingleAsync();
        Assert.True(result.IsSuccess);
        Assert.Single(purchase.Items);
        Assert.Equal(2, purchase.Items.Single().Quantity);
        Assert.Equal(50m, purchase.Subtotal);
        Assert.Equal(55m, purchase.Total);
    }

    [Fact]
    public async Task Register_rejects_inactive_supplier()
    {
        await using ApplicationDbContext context = database.CreateContext();
        (Supplier supplier, Item item) = await CreateSupplierAndItem(context);
        supplier.Deactivate();
        await context.SaveChangesAsync();

        Result result = await new RegisterPurchaseCommandHandler(context)
            .Handle(CreateRegisterCommand(supplier.Id, item.Id), default);

        Assert.True(result.IsFailure);
        Assert.Equal(PurchaseErrors.SupplierNotFound(supplier.Id), result.Error);
        Assert.Empty(await context.Purchases.ToListAsync());
    }

    [Fact]
    public async Task Update_replaces_items_and_commercial_data()
    {
        await using ApplicationDbContext context = database.CreateContext();
        (Supplier supplier, Item originalItem) = await CreateSupplierAndItem(context);
        var replacementItem = new Item("Plata", null);
        context.Items.Add(replacementItem);
        var purchase = new Purchase(supplier.Id, DateTime.UtcNow, "Factura", "F001-1", "PEN", 1,
            "Cash", null, null, "Pending", null, 0, 0, 0);
        purchase.AddItem(originalItem.Id, originalItem.Name, 1, 1, 1, 0, 1, 10);
        context.Purchases.Add(purchase);
        await context.SaveChangesAsync();
        var command = new UpdatePurchaseCommand(purchase.Id, supplier.Id,
            new DateTime(2026, 9, 1, 0, 0, 0, DateTimeKind.Utc),
            "Boleta", "B001-10", "USD", 3.5m, "Credit", null, null, "Confirmed", "Actualizada",
            2m, 4m, 1m, [new UpdatePurchaseItemCommand(replacementItem.Id, replacementItem.Name,
                2, 3, 4, 0, 3, 20)]);

        Result result = await new UpdatePurchaseCommandHandler(context).Handle(command, default);

        context.ChangeTracker.Clear();
        Purchase stored = await context.Purchases.Include(x => x.Items).SingleAsync(x => x.Id == purchase.Id);
        Assert.True(result.IsSuccess);
        Assert.Equal("B001-10", stored.DocumentNumber);
        Assert.Equal("USD", stored.Currency);
        Assert.Equal("Confirmed", stored.Status);
        Assert.Equal(replacementItem.Id, Assert.Single(stored.Items).ItemId);
        Assert.Equal(63m, stored.Total);
    }

    [Fact]
    public async Task Update_rejects_missing_purchase()
    {
        await using ApplicationDbContext context = database.CreateContext();

        Result result = await new UpdatePurchaseCommandHandler(context)
            .Handle(CreateUpdateCommand(999, 999, 999), default);

        Assert.True(result.IsFailure);
        Assert.Equal(PurchaseErrors.NotFound(999), result.Error);
    }

    [Fact]
    public async Task Update_rejects_purchase_with_goods_receipt()
    {
        await using ApplicationDbContext context = database.CreateContext();
        (Supplier supplier, Item item) = await CreateSupplierAndItem(context);
        Purchase purchase = await CreatePurchase(context, supplier, item);
        context.GoodsReceipts.Add(new GoodsReceipt(purchase.Id, DateTime.UtcNow));
        await context.SaveChangesAsync();

        Result result = await new UpdatePurchaseCommandHandler(context)
            .Handle(CreateUpdateCommand(purchase.Id, supplier.Id, item.Id), default);

        Assert.True(result.IsFailure);
        Assert.Equal(PurchaseErrors.AlreadyReceived(purchase.Id), result.Error);
    }

    [Fact]
    public async Task Update_rejects_inactive_supplier()
    {
        await using ApplicationDbContext context = database.CreateContext();
        (Supplier supplier, Item item) = await CreateSupplierAndItem(context);
        Purchase purchase = await CreatePurchase(context, supplier, item);
        supplier.Deactivate();
        await context.SaveChangesAsync();

        Result result = await new UpdatePurchaseCommandHandler(context)
            .Handle(CreateUpdateCommand(purchase.Id, supplier.Id, item.Id), default);

        Assert.True(result.IsFailure);
        Assert.Equal(PurchaseErrors.SupplierNotFound(supplier.Id), result.Error);
    }

    private static RegisterPurchaseCommand CreateRegisterCommand(int supplierId, int itemId) =>
        new(supplierId, new DateTime(2026, 9, 1, 0, 0, 0, DateTimeKind.Utc),
            "Factura", "F001-10", "PEN", 1, "Cash",
            null, null, "Pending", "Compra de prueba", 2m, 5m, 2m,
            [new RegisterPurchaseItemCommand(itemId, "Oro", 1, 2, 3, 0, 2, 25)]);

    private static UpdatePurchaseCommand CreateUpdateCommand(int purchaseId, int supplierId, int itemId) =>
        new(purchaseId, supplierId, new DateTime(2026, 9, 1, 0, 0, 0, DateTimeKind.Utc),
            "Factura", "F001-11", "PEN", 1,
            "Cash", null, null, "Pending", null, 0, 0, 0,
            [new UpdatePurchaseItemCommand(itemId, "Oro", 1, 2, 3, 0, 1, 10)]);

    private static async Task<(Supplier Supplier, Item Item)> CreateSupplierAndItem(ApplicationDbContext context)
    {
        var supplier = new Supplier("Proveedor", "RUC", "20123456789", null, null, null, null, null);
        var item = new Item("Oro", null);
        context.Suppliers.Add(supplier);
        context.Items.Add(item);
        await context.SaveChangesAsync();
        return (supplier, item);
    }

    private static async Task<Purchase> CreatePurchase(
        ApplicationDbContext context, Supplier supplier, Item item)
    {
        var purchase = new Purchase(supplier.Id, DateTime.UtcNow, "Factura", "F001-20", "PEN", 1,
            "Cash", null, null, "Pending", null, 0, 0, 0);
        purchase.AddItem(item.Id, item.Name, 1, 1, 1, 0, 1, 10);
        context.Purchases.Add(purchase);
        await context.SaveChangesAsync();
        return purchase;
    }
}
