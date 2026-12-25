using DeLaSur.Domain.Purchasing;
using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Receiving;

public sealed class GoodsReceipt : AuditableEntity
{
    private readonly List<GoodsReceiptItem> _items = [];
    public int PurchaseId { get; set; }
    public DateTime PurchaseDate { get; set; }
    public decimal Total { get; set; }
    public Purchase? Purchase { get; }
    public IReadOnlyCollection<GoodsReceiptItem> Items => _items.AsReadOnly();
    public GoodsReceipt() { }
    public GoodsReceipt(int purchaseId, DateTime purchaseDate)
    {
        PurchaseId = purchaseId;
        PurchaseDate = purchaseDate;
    }
    public void AddItem(int itemId, string name, decimal length, decimal width, decimal height, decimal carat,
        int quantity, decimal price, int measurementUnitId = 1)
    {
        _items.Add(new(Id, itemId, name, length, width, height, carat, quantity, price, measurementUnitId));
        RecalculateTotal();
    }
    private void RecalculateTotal()
    {
        Total = _items.Sum(i => i.Subtotal);
    }
}
