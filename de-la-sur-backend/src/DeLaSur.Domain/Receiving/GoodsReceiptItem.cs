using DeLaSur.Domain.Catalog;
using DeLaSur.SharedKernel;
using DeLaSur.Domain.ReferenceData;

namespace DeLaSur.Domain.Receiving;

public sealed class GoodsReceiptItem : Entity
{
    public int GoodsReceiptId { get; private set; }
    public int ItemId { get; private set; }
    public string Name { get; private set; }
    public decimal Length { get; private set; }
    public decimal Width { get; private set; }
    public decimal Height { get; private set; }
    public decimal Carat { get; private set; }
    public int MeasurementUnitId { get; private set; }
    public MeasurementUnit? MeasurementUnit { get; }
    public int Quantity { get; private set; }
    public decimal Price { get; private set; }
    public decimal Subtotal { get; private set; }
    public GoodsReceipt? GoodsReceipt { get; }
    public Item? Item { get; }
    public GoodsReceiptItem(int goodsReceiptId, int itemId, string name, decimal length, decimal width, decimal height, decimal carat, int quantity, decimal price, int measurementUnitId = 1)
    {
        GoodsReceiptId = goodsReceiptId;
        ItemId = itemId;
        Name = name;
        Length = length;
        Width = width;
        Height = height;
        Carat = carat;
        MeasurementUnitId = measurementUnitId;
        Quantity = quantity;
        Price = price;
        Subtotal = quantity * price;
    }
}
