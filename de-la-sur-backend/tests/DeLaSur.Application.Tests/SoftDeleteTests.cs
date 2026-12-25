using System.Diagnostics.CodeAnalysis;
using DeLaSur.Application.Manufacturing.Cancel;
using DeLaSur.Application.Products;
using DeLaSur.Application.Purchasing.Cancel;
using DeLaSur.Application.SlotTypes.Deactivate;
using DeLaSur.Application.Suppliers;
using DeLaSur.Domain.Catalog;
using DeLaSur.Domain.Inventory;
using DeLaSur.Domain.Manufacturing;
using DeLaSur.Domain.Products;
using DeLaSur.Domain.Purchasing;
using DeLaSur.Domain.Suppliers;
using DeLaSur.Infrastructure.Database;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DeLaSur.Application.Tests;

[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable",
    Justification = "xUnit disposes the fixture through IAsyncLifetime.")]
public sealed class SoftDeleteTests : IAsyncLifetime
{
    private readonly SqliteApplicationDbContextFactory database = new();

    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync().AsTask();

    [Fact]
    public async Task Delete_supplier_should_deactivate_and_preserve_it()
    {
        await using ApplicationDbContext context = database.CreateContext();
        var supplier = new Supplier("Proveedor", "DNI", "12345678", null, null, null, null, null);
        context.Suppliers.Add(supplier);
        await context.SaveChangesAsync();

        Result result = await new DeactivateSupplierCommandHandler(context).Handle(new(supplier.Id), default);

        context.ChangeTracker.Clear();
        Supplier persisted = await context.Suppliers.SingleAsync(x => x.Id == supplier.Id);
        Assert.True(result.IsSuccess);
        Assert.False(persisted.IsActive);
    }

    [Fact]
    public async Task Delete_product_should_deactivate_product_and_item_and_preserve_them()
    {
        await using ApplicationDbContext context = database.CreateContext();
        var item = new Item("Anillo", null);
        var productType = new ProductType("RING-TEST", "Anillo de prueba");
        context.Items.Add(item);
        context.ProductTypes.Add(productType);
        await context.SaveChangesAsync();
        var product = new Product(item.Id, productType.Id, "SKU-SOFT-DELETE", null, null, "None");
        context.Products.Add(product);
        await context.SaveChangesAsync();

        Result result = await new DeactivateProductCommandHandler(context).Handle(new(product.Id), default);

        context.ChangeTracker.Clear();
        Product persistedProduct = await context.Products.SingleAsync(x => x.Id == product.Id);
        Item persistedItem = await context.Items.SingleAsync(x => x.Id == item.Id);
        Assert.True(result.IsSuccess);
        Assert.False(persistedProduct.IsActive);
        Assert.False(persistedItem.IsActive);
    }

    [Fact]
    public async Task Delete_slot_type_should_deactivate_and_preserve_it()
    {
        await using ApplicationDbContext context = database.CreateContext();
        var slotType = new SlotType("CENTER-TEST", "Centro de prueba", "Gem");
        context.SlotTypes.Add(slotType);
        await context.SaveChangesAsync();

        Result result = await new DeactivateSlotTypeCommandHandler(context).Handle(new(slotType.Id), default);

        context.ChangeTracker.Clear();
        SlotType persisted = await context.SlotTypes.SingleAsync(x => x.Id == slotType.Id);
        Assert.True(result.IsSuccess);
        Assert.False(persisted.IsActive);
    }

    [Fact]
    public async Task Delete_purchase_should_cancel_and_preserve_it()
    {
        await using ApplicationDbContext context = database.CreateContext();
        var supplier = new Supplier("Proveedor compra", "DNI", "87654321", null, null, null, null, null);
        context.Suppliers.Add(supplier);
        await context.SaveChangesAsync();
        var purchase = new Purchase(supplier.Id, DateTime.UtcNow, "Factura", "F001-1", "PEN", 1,
            "Cash", null, null, "Pending", null, 0, 0, 0);
        context.Purchases.Add(purchase);
        await context.SaveChangesAsync();

        Result result = await new CancelPurchaseCommandHandler(context).Handle(new(purchase.Id), default);

        context.ChangeTracker.Clear();
        Purchase persisted = await context.Purchases.SingleAsync(x => x.Id == purchase.Id);
        Assert.True(result.IsSuccess);
        Assert.Equal("Cancelled", persisted.Status);
    }

    [Fact]
    public async Task Delete_manufacturing_order_should_cancel_and_preserve_it()
    {
        await using ApplicationDbContext context = database.CreateContext();
        var item = new Item("Producto fabricado", null);
        var productType = new ProductType("MADE-TEST", "Fabricado de prueba");
        var vaultType = new VaultType("FINISHED-TEST", "Terminados de prueba");
        context.Items.Add(item);
        context.ProductTypes.Add(productType);
        context.VaultTypes.Add(vaultType);
        await context.SaveChangesAsync();
        var product = new Product(item.Id, productType.Id, "SKU-MADE-TEST", null, null, "None");
        var vault = new Vault(vaultType.Id, "Bóveda terminados prueba");
        context.Products.Add(product);
        context.Vaults.Add(vault);
        await context.SaveChangesAsync();
        var order = new ManufacturingOrder(product.Id, vault.Id, 1, null);
        context.ManufacturingOrders.Add(order);
        await context.SaveChangesAsync();

        Result result = await new CancelManufacturingOrderCommandHandler(context).Handle(new(order.Id), default);

        context.ChangeTracker.Clear();
        ManufacturingOrder persisted = await context.ManufacturingOrders.SingleAsync(x => x.Id == order.Id);
        Assert.True(result.IsSuccess);
        Assert.Equal(ManufacturingStatus.Cancelled, persisted.Status);
    }
}
