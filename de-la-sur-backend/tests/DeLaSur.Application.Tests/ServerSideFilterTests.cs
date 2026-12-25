using System.Diagnostics.CodeAnalysis;
using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Complaints;
using DeLaSur.Application.Manufacturing.Get;
using DeLaSur.Application.Purchasing.Get;
using DeLaSur.Application.Sales.Get;
using DeLaSur.Domain.Billing;
using DeLaSur.Domain.Catalog;
using DeLaSur.Domain.Complaints;
using DeLaSur.Domain.Inventory;
using DeLaSur.Domain.Manufacturing;
using DeLaSur.Domain.Products;
using DeLaSur.Domain.Purchasing;
using DeLaSur.Domain.Sales;
using DeLaSur.Domain.Suppliers;
using DeLaSur.Infrastructure.Database;
using DeLaSur.SharedKernel;
using Xunit;

namespace DeLaSur.Application.Tests;

[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable",
    Justification = "xUnit disposes the fixture through IAsyncLifetime.")]
public sealed class ServerSideFilterTests : IAsyncLifetime
{
    private readonly SqliteApplicationDbContextFactory database = new();

    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync().AsTask();

    [Fact]
    public async Task Sales_apply_search_date_status_and_pagination_on_server()
    {
        await using ApplicationDbContext context = database.CreateContext();
        string marker = $"Venta-{Guid.NewGuid():N}";
        DateTime targetDate = UtcDate(2026, 9, 4);
        var first = new Sale(targetDate.AddHours(8), "70000001", $"{marker}-A");
        var second = new Sale(targetDate.AddHours(9), "70000002", $"{marker}-B");
        var excludedByDate = new Sale(targetDate.AddDays(-1), "70000003", $"{marker}-C");
        var excludedByStatus = new Sale(targetDate.AddHours(10), "70000004", $"{marker}-D");
        context.Sales.AddRange(first, second, excludedByDate, excludedByStatus);
        await context.SaveChangesAsync();
        context.ElectronicInvoices.AddRange(
            InvoiceFor(first.Id, 1, ElectronicInvoiceStatusCode.Accepted),
            InvoiceFor(second.Id, 2, ElectronicInvoiceStatusCode.Accepted),
            InvoiceFor(excludedByDate.Id, 3, ElectronicInvoiceStatusCode.Accepted),
            InvoiceFor(excludedByStatus.Id, 4, ElectronicInvoiceStatusCode.Pending));
        await context.SaveChangesAsync();

        Result<PagedResponse<SaleResponse>> result = await new GetSalesQueryHandler(context).Handle(
            new GetSalesQuery(2, 1, marker, targetDate, 3), default);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value.TotalItems);
        Assert.Equal(2, result.Value.Page);
        Assert.Single(result.Value.Items);
        Assert.All(result.Value.Items,
            sale => Assert.Equal(ElectronicInvoiceStatusCode.Accepted, sale.InvoiceStatus));
    }

    [Fact]
    public async Task Purchases_apply_supplier_date_status_and_pagination_on_server()
    {
        await using ApplicationDbContext context = database.CreateContext();
        string marker = $"Proveedor-{Guid.NewGuid():N}";
        DateTime from = UtcDate(2026, 9, 1);
        DateTime to = UtcDate(2026, 9, 5);
        var supplier = new Supplier(marker, "RUC", UniqueDocument(), null, null, null, null, null);
        context.Suppliers.Add(supplier);
        await context.SaveChangesAsync();
        context.Purchases.AddRange(
            PurchaseFor(supplier.Id, from.AddDays(1), "F001-1", "Confirmed"),
            PurchaseFor(supplier.Id, from.AddDays(2), "F001-2", "Confirmed"),
            PurchaseFor(supplier.Id, from.AddDays(-1), "F001-3", "Confirmed"),
            PurchaseFor(supplier.Id, from.AddDays(3), "F001-4", "Pending"));
        await context.SaveChangesAsync();

        Result<PagedResponse<GetPurchaseResponse>> result = await new GetPurchaseQueryHandler(context).Handle(
            new GetPurchaseQuery(2, 1, marker, from, to, "Confirmed"), default);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value.TotalItems);
        Assert.Equal(2, result.Value.Page);
        GetPurchaseResponse item = Assert.Single(result.Value.Items);
        Assert.Equal("Confirmed", item.Status);
        Assert.Equal(marker, item.SupplierName);
    }

    [Fact]
    public async Task Manufacturing_applies_product_status_and_pagination_on_server()
    {
        await using ApplicationDbContext context = database.CreateContext();
        string marker = $"Fabricacion-{Guid.NewGuid():N}";
        var productType = new ProductType($"TYPE-{Guid.NewGuid():N}", "Tipo");
        var vaultType = new VaultType($"VAULT-{Guid.NewGuid():N}", "Terminados");
        context.AddRange(productType, vaultType);
        await context.SaveChangesAsync();
        var vault = new Vault(vaultType.Id, $"{marker}-Vault");
        var firstItem = new Item($"{marker}-A", null);
        var secondItem = new Item($"{marker}-B", null);
        var thirdItem = new Item($"{marker}-C", null);
        context.AddRange(vault, firstItem, secondItem, thirdItem);
        await context.SaveChangesAsync();
        var firstProduct = new Product(firstItem.Id, productType.Id, $"SKU-{Guid.NewGuid():N}", null, null, "None");
        var secondProduct = new Product(secondItem.Id, productType.Id, $"SKU-{Guid.NewGuid():N}", null, null, "None");
        var thirdProduct = new Product(thirdItem.Id, productType.Id, $"SKU-{Guid.NewGuid():N}", null, null, "None");
        context.Products.AddRange(firstProduct, secondProduct, thirdProduct);
        await context.SaveChangesAsync();
        var first = new ManufacturingOrder(firstProduct.Id, vault.Id, 1, null);
        var second = new ManufacturingOrder(secondProduct.Id, vault.Id, 1, null);
        var excludedByStatus = new ManufacturingOrder(thirdProduct.Id, vault.Id, 1, null);
        excludedByStatus.Confirm(DateTime.UtcNow);
        context.ManufacturingOrders.AddRange(first, second, excludedByStatus);
        await context.SaveChangesAsync();

        Result<PagedResponse<ManufacturingOrderResponse>> result =
            await new GetManufacturingOrdersQueryHandler(context).Handle(
                new GetManufacturingOrdersQuery(2, 1, marker, "Pending"), default);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value.TotalItems);
        Assert.Equal(2, result.Value.Page);
        ManufacturingOrderResponse item = Assert.Single(result.Value.Items);
        Assert.Equal("Pending", item.Status);
        Assert.Contains(marker, item.ProductName);
    }

    [Fact]
    public async Task Complaints_apply_consumer_type_status_and_pagination_on_server()
    {
        await using ApplicationDbContext context = database.CreateContext();
        string marker = $"Consumidor-{Guid.NewGuid():N}";
        Complaint first = ComplaintFor($"{marker}-A", "Claim");
        Complaint second = ComplaintFor($"{marker}-B", "Claim");
        Complaint excludedByType = ComplaintFor($"{marker}-C", "Complaint");
        Complaint excludedByStatus = ComplaintFor($"{marker}-D", "Claim");
        excludedByStatus.Respond("Atendido");
        context.Complaints.AddRange(first, second, excludedByType, excludedByStatus);
        await context.SaveChangesAsync();
        foreach (Complaint complaint in new[] { first, second, excludedByType, excludedByStatus })
        {
            complaint.AssignCode();
        }
        await context.SaveChangesAsync();

        Result<PagedResponse<ComplaintResponse>> result = await new GetComplaintsQueryHandler(context).Handle(
            new GetComplaintsQuery(2, 1, marker, "Claim", "Pending"), default);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value.TotalItems);
        Assert.Equal(2, result.Value.Page);
        ComplaintResponse item = Assert.Single(result.Value.Items);
        Assert.Equal("Claim", item.Type);
        Assert.Equal("Pending", item.Status);
        Assert.Contains(marker, item.ConsumerName);
    }

    private static ElectronicInvoice InvoiceFor(
        int saleId, int number, ElectronicInvoiceStatusCode status) =>
        new(ElectronicInvoiceType.Receipt, "B001", number, "70000000", "Cliente", 100m, 18m,
            status, "Test", null, saleId);

    private static Purchase PurchaseFor(int supplierId, DateTime date, string document, string status) =>
        new(supplierId, date, "Factura", document, "PEN", 1, "Cash", null, null,
            status, null, 0, 0, 0);

    private static Complaint ComplaintFor(string consumerName, string type) =>
        new(consumerName, "DNI", "76543210", "Lima", "999999999", "customer@example.com",
            false, null, null, null, null, "Product", "Anillo", 100m, type,
            "Detalle suficientemente extenso.", "Solicito una solución.");

    private static DateTime UtcDate(int year, int month, int day) =>
        new(year, month, day, 0, 0, 0, DateTimeKind.Utc);

    private static string UniqueDocument() => $"20{Guid.NewGuid():N}"[..11];
}
