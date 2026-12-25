using DeLaSur.Domain.Purchasing;
using DeLaSur.Domain.Suppliers;
using Xunit;

namespace DeLaSur.Domain.Tests;

public sealed class PurchasingAndSupplierTests
{
    [Fact]
    public void Purchase_should_calculate_commercial_totals()
    {
        var purchase = new Purchase(1, new DateTime(2026, 7, 20, 0, 0, 0, DateTimeKind.Utc), "Factura", "F001-10", "PEN", 1,
            "Cash", null, null, "Confirmed", null, 10, 18, 2);
        purchase.AddItem(1, "Gem", 1, 1, 1, 1, 2, 50);

        Assert.Equal(100, purchase.Subtotal);
        Assert.Equal(110, purchase.Total);
    }

    [Fact]
    public void Supplier_should_normalize_identity_data()
    {
        var supplier = new Supplier("  Acme  ", " ruc ", " 20123456789 ", null, null, null, null, null);

        Assert.Equal("Acme", supplier.Name);
        Assert.Equal("RUC", supplier.DocumentType);
        Assert.Equal("20123456789", supplier.DocumentNumber);
        Assert.True(supplier.IsActive);
    }
}
