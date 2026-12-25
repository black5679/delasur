using System.Diagnostics.CodeAnalysis;
using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Inventory.RegisterOrUpdate;
using DeLaSur.Application.Manufacturing.Confirm;
using DeLaSur.Application.Purchasing.Confirm;
using DeLaSur.Application.Receiving.Register;
using DeLaSur.Domain.Catalog;
using DeLaSur.Domain.Inventory;
using DeLaSur.Domain.Manufacturing;
using DeLaSur.Domain.Products;
using DeLaSur.Domain.Purchasing;
using DeLaSur.Domain.Suppliers;
using DeLaSur.Infrastructure.Database;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Xunit;

namespace DeLaSur.Application.Tests;

[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable",
    Justification = "xUnit disposes the fixture through IAsyncLifetime.")]
public sealed class TransactionAndConcurrencyTests : IAsyncLifetime
{
    private readonly SqliteApplicationDbContextFactory database = new();

    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync().AsTask();

    [Fact]
    public async Task Stock_rejects_a_write_with_a_stale_row_version()
    {
        int stockId;
        await using (ApplicationDbContext setup = database.CreateContext())
        {
            ItemStock stock = await CreateStockAsync(setup, 5);
            stockId = stock.Id;
        }

        await using ApplicationDbContext staleContext = database.CreateContext();
        ItemStock staleStock = await staleContext.ItemStocks.SingleAsync(stock => stock.Id == stockId);

        await using (ApplicationDbContext winningContext = database.CreateContext())
        {
            ItemStock winningStock = await winningContext.ItemStocks.SingleAsync(stock => stock.Id == stockId);
            winningStock.Update(-2);
            await winningContext.SaveChangesAsync();
            // SQLite does not generate SQL Server rowversion values; advance it explicitly
            // to reproduce an external concurrent write in this provider-independent test.
            await winningContext.Database.ExecuteSqlRawAsync(
                "UPDATE ItemStock SET RowVersion = X'0000000000000002' WHERE Id = {0}", stockId);
        }

        staleStock.Update(-4);

        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => staleContext.SaveChangesAsync());
        await using ApplicationDbContext verification = database.CreateContext();
        Assert.Equal(3, await verification.ItemStocks.Where(stock => stock.Id == stockId)
            .Select(stock => stock.Stock).SingleAsync());
    }

    [Fact]
    public async Task Receipt_rolls_back_inventory_when_the_operation_fails_after_saving()
    {
        int purchaseId;
        int itemId;
        int vaultId;
        await using (ApplicationDbContext setup = database.CreateContext())
        {
            (Purchase purchase, Item item, Vault vault) = await CreateConfirmedPurchaseAsync(setup);
            purchaseId = purchase.Id;
            itemId = item.Id;
            vaultId = vault.Id;
        }

        await using (ApplicationDbContext context = database.CreateContext())
        {
            var inventoryHandler = new SavingThenThrowingInventoryHandler(context);
            var handler = new RegisterGoodsReceiptCommandHandler(
                context, new TestDateTimeProvider(), inventoryHandler);

            await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(
                new RegisterGoodsReceiptCommand(purchaseId,
                    [new RegisterGoodsReceiptItemCommand(itemId, vaultId, 1, 10m)]), default));
        }

        await using ApplicationDbContext verification = database.CreateContext();
        Assert.Empty(await verification.GoodsReceipts.Where(receipt => receipt.PurchaseId == purchaseId).ToListAsync());
        Assert.Empty(await verification.ItemStocks.Where(stock => stock.ItemId == itemId).ToListAsync());
        Assert.Equal("Confirmed", await verification.Purchases.Where(purchase => purchase.Id == purchaseId)
            .Select(purchase => purchase.StatusId == 2 ? "Confirmed" : "Other").SingleAsync());
    }

    [Fact]
    public async Task Manufacturing_rolls_back_stock_and_status_when_save_completion_fails()
    {
        ManufacturingFixture fixture;
        await using (ApplicationDbContext setup = database.CreateContext())
        {
            fixture = await CreateManufacturingFixtureAsync(setup);
        }

        await using (ApplicationDbContext context = database.CreateContext(new ThrowAfterSaveInterceptor()))
        {
            var handler = new ConfirmManufacturingOrderCommandHandler(context, new TestDateTimeProvider());
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                handler.Handle(new ConfirmManufacturingOrderCommand(fixture.OrderId), default));
        }

        await using ApplicationDbContext verification = database.CreateContext();
        Assert.Equal(6, await verification.ItemStocks.Where(stock => stock.Id == fixture.RawStockId)
            .Select(stock => stock.Stock).SingleAsync());
        Assert.Equal(0, await verification.ItemStocks.Where(stock => stock.Id == fixture.OutputStockId)
            .Select(stock => stock.Stock).SingleAsync());
        Assert.Equal(1, await verification.ManufacturingOrders.Where(order => order.Id == fixture.OrderId)
            .Select(order => order.StatusId).SingleAsync());
    }

    [Fact]
    public async Task Duplicate_manufacturing_confirmation_does_not_consume_stock_twice()
    {
        ManufacturingFixture fixture;
        await using (ApplicationDbContext setup = database.CreateContext())
        {
            fixture = await CreateManufacturingFixtureAsync(setup);
        }

        await using (ApplicationDbContext firstContext = database.CreateContext())
        {
            Result first = await new ConfirmManufacturingOrderCommandHandler(firstContext, new TestDateTimeProvider())
                .Handle(new ConfirmManufacturingOrderCommand(fixture.OrderId), default);
            Assert.True(first.IsSuccess);
        }

        await using (ApplicationDbContext secondContext = database.CreateContext())
        {
            Result duplicate = await new ConfirmManufacturingOrderCommandHandler(secondContext, new TestDateTimeProvider())
                .Handle(new ConfirmManufacturingOrderCommand(fixture.OrderId), default);
            Assert.True(duplicate.IsFailure);
            Assert.Equal(ManufacturingErrors.InvalidState, duplicate.Error);
        }

        await using ApplicationDbContext verification = database.CreateContext();
        Assert.Equal(2, await verification.ItemStocks.Where(stock => stock.Id == fixture.RawStockId)
            .Select(stock => stock.Stock).SingleAsync());
        Assert.Equal(2, await verification.ItemStocks.Where(stock => stock.Id == fixture.OutputStockId)
            .Select(stock => stock.Stock).SingleAsync());
    }

    [Fact]
    public async Task Duplicate_purchase_confirmation_is_rejected()
    {
        int purchaseId;
        await using (ApplicationDbContext setup = database.CreateContext())
        {
            (Purchase purchase, _, _) = await CreatePendingPurchaseAsync(setup);
            purchaseId = purchase.Id;
        }

        await using (ApplicationDbContext firstContext = database.CreateContext())
        {
            Result first = await new ConfirmPurchaseCommandHandler(firstContext)
                .Handle(new ConfirmPurchaseCommand(purchaseId), default);
            Assert.True(first.IsSuccess);
        }

        await using ApplicationDbContext secondContext = database.CreateContext();
        Result duplicate = await new ConfirmPurchaseCommandHandler(secondContext)
            .Handle(new ConfirmPurchaseCommand(purchaseId), default);

        Assert.True(duplicate.IsFailure);
        Assert.Equal(PurchaseErrors.CannotConfirm(purchaseId), duplicate.Error);
        Assert.Equal(2, await secondContext.Purchases.Where(purchase => purchase.Id == purchaseId)
            .Select(purchase => purchase.StatusId).SingleAsync());
    }

    private static async Task<ItemStock> CreateStockAsync(ApplicationDbContext context, int quantity)
    {
        var item = new Item($"Item-{Guid.NewGuid():N}", null);
        var vaultType = new VaultType($"VT-{Guid.NewGuid():N}", "Principal");
        context.AddRange(item, vaultType);
        await context.SaveChangesAsync();
        var vault = new Vault(vaultType.Id, $"Vault-{Guid.NewGuid():N}");
        context.Vaults.Add(vault);
        await context.SaveChangesAsync();
        var stock = new ItemStock(item.Id, vault.Id, "Stock", 0, 0, 0, 0, quantity);
        context.ItemStocks.Add(stock);
        await context.SaveChangesAsync();
        return stock;
    }

    private static async Task<(Purchase Purchase, Item Item, Vault Vault)> CreatePendingPurchaseAsync(
        ApplicationDbContext context)
    {
        var supplier = new Supplier("Proveedor", "RUC", $"20{Guid.NewGuid():N}"[..11],
            null, null, null, null, null);
        var item = new Item($"Material-{Guid.NewGuid():N}", null);
        var vaultType = new VaultType($"VT-{Guid.NewGuid():N}", "Materia prima");
        context.AddRange(supplier, item, vaultType);
        await context.SaveChangesAsync();
        var vault = new Vault(vaultType.Id, $"Vault-{Guid.NewGuid():N}");
        context.Vaults.Add(vault);
        var purchase = new Purchase(supplier.Id, TestDateTimeProvider.Value, "Factura",
            $"F-{Guid.NewGuid():N}", "PEN", 1, "Cash", null, null, "Pending", null, 0, 0, 0);
        purchase.AddItem(item.Id, item.Name, 0, 0, 0, 0, 1, 10m);
        context.Purchases.Add(purchase);
        await context.SaveChangesAsync();
        return (purchase, item, vault);
    }

    private static async Task<(Purchase Purchase, Item Item, Vault Vault)> CreateConfirmedPurchaseAsync(
        ApplicationDbContext context)
    {
        (Purchase purchase, Item item, Vault vault) = await CreatePendingPurchaseAsync(context);
        purchase.Confirm();
        await context.SaveChangesAsync();
        return (purchase, item, vault);
    }

    private static async Task<ManufacturingFixture> CreateManufacturingFixtureAsync(ApplicationDbContext context)
    {
        var rawItem = new Item($"Raw-{Guid.NewGuid():N}", null);
        var productItem = new Item($"Product-{Guid.NewGuid():N}", null);
        var rawType = new VaultType($"RAW-{Guid.NewGuid():N}", "Materia prima");
        var finishedType = new VaultType($"FIN-{Guid.NewGuid():N}", "Producto terminado");
        var productType = new ProductType($"PT-{Guid.NewGuid():N}", "General");
        context.AddRange(rawItem, productItem, rawType, finishedType, productType);
        await context.SaveChangesAsync();
        var rawVault = new Vault(rawType.Id, $"Raw vault-{Guid.NewGuid():N}");
        var finishedVault = new Vault(finishedType.Id, $"Finished vault-{Guid.NewGuid():N}");
        context.Vaults.AddRange(rawVault, finishedVault);
        await context.SaveChangesAsync();
        var product = new Product(productItem.Id, productType.Id, $"SKU-{Guid.NewGuid():N}", null, null, "None");
        context.Products.Add(product);
        await context.SaveChangesAsync();
        ItemStock rawStock = await InsertStockAsync(context, rawItem.Id, rawVault.Id, 6);
        ItemStock outputStock = await InsertStockAsync(context, productItem.Id, finishedVault.Id, 0);
        var order = new ManufacturingOrder(product.Id, finishedVault.Id, 2, null);
        context.ManufacturingOrders.Add(order);
        await context.SaveChangesAsync();
        order.ReplaceMaterials([(rawStock.Id, 4, rawStock.Name)]);
        await context.SaveChangesAsync();
        return new ManufacturingFixture(order.Id, rawStock.Id, outputStock.Id);
    }

    private static async Task<ItemStock> InsertStockAsync(
        ApplicationDbContext context, int itemId, int vaultId, int quantity)
    {
        var stock = new ItemStock(itemId, vaultId, "Stock", 0, 0, 0, 0, quantity);
        context.ItemStocks.Add(stock);
        await context.SaveChangesAsync();
        return stock;
    }

    private sealed record ManufacturingFixture(int OrderId, int RawStockId, int OutputStockId);

    private sealed class TestDateTimeProvider : IDateTimeProvider
    {
        public static DateTime Value => new(2026, 9, 6, 0, 0, 0, DateTimeKind.Utc);
        public DateTime UtcNow => Value;
    }

    private sealed class SavingThenThrowingInventoryHandler(IApplicationDbContext context)
        : ICommandHandler<RegisterOrUpdateInventoryCommand>
    {
        public async Task<Result> Handle(
            RegisterOrUpdateInventoryCommand command, CancellationToken cancellationToken)
        {
            RegisterOrUpdateItemStockCommand line = Assert.Single(command.ItemStocks);
            context.ItemStocks.Add(new ItemStock(line.ItemId, line.VaultId, line.Name,
                line.Length, line.Width, line.Height, line.Carat, line.Stock));
            await context.SaveChangesAsync(cancellationToken);
            throw new InvalidOperationException("Simulated failure after inventory save.");
        }
    }

    private sealed class ThrowAfterSaveInterceptor : SaveChangesInterceptor
    {
        public override ValueTask<int> SavedChangesAsync(
            SaveChangesCompletedEventData eventData, int result,
            CancellationToken cancellationToken = default) =>
            ValueTask.FromException<int>(new InvalidOperationException("Simulated post-save failure."));
    }
}
