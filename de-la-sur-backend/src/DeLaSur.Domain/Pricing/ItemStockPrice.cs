using DeLaSur.Domain.Inventory;
using DeLaSur.SharedKernel;
using DeLaSur.Domain.ReferenceData;

namespace DeLaSur.Domain.Pricing;

public sealed class ItemStockPrice : AuditableEntity
{
    public int ItemStockId { get; private set; }
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = null!;
    public Currency? CurrencyType { get; }
    public ItemStock? ItemStock { get; }

    public ItemStockPrice() { }

    public ItemStockPrice(int itemStockId, decimal amount, string currency)
    {
        ItemStockId = itemStockId;
        Amount = amount;
        Currency = currency;
    }

    public void Update(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }
}
