using DeLaSur.Domain.Catalog;
using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.RawMaterials;

public sealed class Gem : AuditableEntity
{
    public int ItemId { get; private set; }
    public int ClarityId { get; private set; }
    public int ColorId { get; private set; }
    public int CutId { get; private set; }
    public int GemSubcategoryId { get; private set; }
    public Item? Item { get; set; }
    public Clarity? Clarity { get; }
    public Color? Color { get; }
    public Cut? Cut { get; }
    public GemSubcategory? GemSubcategory { get; }
    public Gem() { }
    public Gem(int clarityId, int colorId, int cutId, int gemSubcategoryId, string name, string? description)
    {
        ClarityId = clarityId;
        ColorId = colorId;
        CutId = cutId;
        GemSubcategoryId = gemSubcategoryId;
        Item = new(name, description);
        ItemId = Item.Id;
    }
}
