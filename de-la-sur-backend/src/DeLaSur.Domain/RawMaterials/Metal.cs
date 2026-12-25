using DeLaSur.Domain.Catalog;
using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.RawMaterials;

public sealed class Metal : AuditableEntity
{
    public int ItemId { get; private set; }
    public int ColorId { get; private set; }
    public int PurityId { get; private set; }
    public int MetalSubcategoryId { get; private set; }
    public Item? Item { get; }
    public Color? Color { get; }
    public Purity? Purity { get; }
    public MetalSubcategory? MetalSubcategory { get; }
    public Metal() { }
    public Metal(int colorId, int purityId, int metalSubcategory, string name, string? description)
    {
        ColorId = colorId;
        PurityId = purityId;
        MetalSubcategoryId = metalSubcategory;
        Item = new(name, description);
        ItemId = Item.Id;
    }
}
