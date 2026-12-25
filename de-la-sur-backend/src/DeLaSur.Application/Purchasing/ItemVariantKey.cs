using DeLaSur.Domain.Purchasing;
using DeLaSur.Domain.Receiving;

namespace DeLaSur.Application.Purchasing;

internal readonly record struct ItemVariantKey(int ItemId, decimal Length, decimal Width, decimal Height, decimal Carat)
{
    public static ItemVariantKey From(PurchaseItem item) => new(item.ItemId, item.Length, item.Width, item.Height, item.Carat);
    public static ItemVariantKey From(GoodsReceiptItem item) => new(item.ItemId, item.Length, item.Width, item.Height, item.Carat);
}
