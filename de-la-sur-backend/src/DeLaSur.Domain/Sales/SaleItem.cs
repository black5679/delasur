using DeLaSur.Domain.Catalog;
using DeLaSur.Domain.Inventory;
using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Sales;

public sealed class SaleItem : Entity
{
    public int SaleId { get; private set; }
    public int ItemStockId { get; private set; }
    public int ItemId { get; private set; }
    public string Name { get; private set; }
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal Subtotal { get; private set; }
    public Sale? Sale { get; }
    public ItemStock? ItemStock { get; }
    public Item? Item { get; }

    public SaleItem(int saleId, int itemStockId, int itemId, string name, int quantity, decimal unitPrice)
    {
        SaleId = saleId;
        ItemStockId = itemStockId;
        ItemId = itemId;
        Name = name;
        Quantity = quantity;
        UnitPrice = unitPrice;
        Subtotal = quantity * unitPrice;
    }
}

