using DeLaSur.Domain.ReferenceData;
using DeLaSur.Domain.Suppliers;
using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Purchasing;

public sealed class Purchase : AuditableEntity
{
    private readonly List<PurchaseItem> _items = [];
    public int SupplierId { get; private set; }
    public DateTime PurchaseDate { get; private set; }
    public string DocumentType { get; private set; } = null!;
    public string DocumentNumber { get; private set; } = null!;
    public string Currency { get; private set; } = "PEN";
    public decimal ExchangeRate { get; private set; } = 1;
    public string PaymentTerm { get; private set; } = "Cash";
    public DateTime? DueDate { get; private set; }
    public DateTime? ExpectedDeliveryDate { get; private set; }
    public int StatusId { get; private set; } = 1;
    public string Status => StatusId switch { 1 => "Pending", 2 => "Confirmed", 3 => "Received", 4 => "Cancelled", _ => "Unknown" };
    public string? Notes { get; private set; }
    public decimal Subtotal { get; private set; }
    public decimal Discount { get; private set; }
    public decimal Tax { get; private set; }
    public decimal OtherCosts { get; private set; }
    public decimal Total { get; private set; }
    public Supplier? Supplier { get; }
    public PurchaseStatus? PurchaseStatus { get; }
    public VoucherType? VoucherType { get; }
    public Currency? CurrencyType { get; }
    public PaymentTerm? PaymentTermType { get; }
    public IReadOnlyCollection<PurchaseItem> Items => _items.AsReadOnly();
    private Purchase() { }
    public Purchase(DateTime purchaseDate) => PurchaseDate = purchaseDate;
    public Purchase(int supplierId, DateTime purchaseDate, string documentType, string documentNumber,
        string currency, decimal exchangeRate, string paymentTerm, DateTime? dueDate,
        DateTime? expectedDeliveryDate, string status, string? notes, decimal discount, decimal tax, decimal otherCosts) =>
        UpdateCommercialData(supplierId, purchaseDate, documentType, documentNumber, currency, exchangeRate,
            paymentTerm, dueDate, expectedDeliveryDate, status, notes, discount, tax, otherCosts);
    public void UpdateCommercialData(int supplierId, DateTime purchaseDate, string documentType, string documentNumber,
        string currency, decimal exchangeRate, string paymentTerm, DateTime? dueDate,
        DateTime? expectedDeliveryDate, string status, string? notes, decimal discount, decimal tax, decimal otherCosts)
    {
        SupplierId = supplierId;
        PurchaseDate = purchaseDate;
        DocumentType = documentType.Trim();
        DocumentNumber = documentNumber.Trim();
        Currency = currency.Trim().ToUpperInvariant();
        ExchangeRate = exchangeRate;
        PaymentTerm = paymentTerm;
        DueDate = dueDate;
        ExpectedDeliveryDate = expectedDeliveryDate;
        StatusId = GetStatusId(status);
        Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
        Discount = discount;
        Tax = tax;
        OtherCosts = otherCosts;
        RecalculateTotal();
    }
    public void AddItem(int itemId, string name, decimal length, decimal width, decimal height, decimal carat,
        int quantity, decimal price, int measurementUnitId = 1)
    { _items.Add(new(Id, itemId, name, length, width, height, carat, quantity, price, measurementUnitId)); RecalculateTotal(); }
    public void ClearItems() { _items.Clear(); RecalculateTotal(); }
    public void MarkAsReceived() => StatusId = 3;
    public void Confirm() => StatusId = 2;
    public void Cancel() => StatusId = 4;
    private static int GetStatusId(string status) => status switch
    {
        "Pending" => 1,
        "Confirmed" => 2,
        "Received" => 3,
        "Cancelled" => 4,
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, "Unknown purchase status.")
    };
    private void RecalculateTotal() { Subtotal = _items.Sum(i => i.Subtotal); Total = Subtotal - Discount + Tax + OtherCosts; }
}
