using DeLaSur.Domain.Catalog;
using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Products;

public sealed class ProductMaterial : Entity
{
    public int ProductId { get; private set; }
    public int ItemId { get; private set; }
    public int Quantity { get; private set; }
    public int SlotTypeId { get; private set; }
    public string SlotName { get; private set; } = null!;
    public decimal EstimatedWeight { get; private set; }
    public string WeightUnit { get; private set; } = null!;
    public decimal WastePercentage { get; private set; }
    public bool IsRequired { get; private set; }
    public string? Position { get; private set; }
    public string? Shape { get; private set; }
    public decimal? Length { get; private set; }
    public decimal? Width { get; private set; }
    public Product? Product { get; }
    public Item? Item { get; }
    public SlotType? SlotType { get; }
    public WeightUnit? WeightUnitType { get; }
    public MaterialPosition? MaterialPosition { get; }
    public MaterialShape? MaterialShape { get; }

    private ProductMaterial() { }

    public ProductMaterial(int productId, ProductRecipeSlotValue value)
    {
        ProductId = productId;
        ItemId = value.ItemId;
        Quantity = value.Quantity;
        SlotTypeId = value.SlotTypeId;
        SlotName = value.SlotName.Trim();
        EstimatedWeight = value.EstimatedWeight;
        WeightUnit = value.WeightUnit;
        WastePercentage = value.WastePercentage;
        IsRequired = value.IsRequired;
        Position = string.IsNullOrWhiteSpace(value.Position) ? null : value.Position.Trim();
        Shape = string.IsNullOrWhiteSpace(value.Shape) ? null : value.Shape.Trim();
        Length = value.Length;
        Width = value.Width;
    }
}
