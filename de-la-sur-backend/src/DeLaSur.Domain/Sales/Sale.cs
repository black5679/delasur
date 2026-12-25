using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Sales;

public sealed class Sale : AuditableEntity
{
    private readonly List<SaleItem> items = [];

    public DateTime SaleDate { get; private set; }
    public string CustomerDocumentNumber { get; private set; } = null!;
    public string CustomerName { get; private set; } = null!;
    public decimal Subtotal { get; private set; }
    public decimal TaxTotal { get; private set; }
    public decimal Total { get; private set; }
    public string? PaymentReference { get; private set; }
    public IReadOnlyCollection<SaleItem> Items => items.AsReadOnly();

    public Sale() { }

    public Sale(DateTime saleDate, string customerDocumentNumber, string customerName, string? paymentReference = null)
    {
        SaleDate = saleDate;
        CustomerDocumentNumber = customerDocumentNumber;
        CustomerName = customerName;
        PaymentReference = paymentReference;
    }

    public void AddItem(int itemStockId, int itemId, string name, int quantity, decimal unitPrice)
    {
        items.Add(new SaleItem(Id, itemStockId, itemId, name, quantity, unitPrice));
        RecalculateTotals();
    }

    private void RecalculateTotals()
    {
        Total = items.Sum(item => item.Subtotal);
        Subtotal = decimal.Round(Total / 1.18m, 2, MidpointRounding.AwayFromZero);
        TaxTotal = Total - Subtotal;
    }
}
