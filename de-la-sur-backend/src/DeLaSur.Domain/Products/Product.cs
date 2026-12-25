using DeLaSur.Domain.Catalog;
using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Products;

public sealed class Product : AuditableEntity
{
    private readonly List<ProductMaterial> materials = [];
    private readonly List<ProductImage> images = [];
    public int ItemId { get; private set; }
    public int ProductTypeId { get; private set; }
    public string Sku { get; private set; } = null!;
    public string? Collection { get; private set; }
    public string? Subtype { get; private set; }
    public string GemConfiguration { get; private set; } = null!;
    public Item? Item { get; }
    public ProductType? ProductType { get; }
    public ProductCollection? ProductCollection { get; }
    public ProductSubtype? ProductSubtype { get; }
    public GemConfigurationType? GemConfigurationType { get; }
    public IReadOnlyCollection<ProductMaterial> Materials => materials.AsReadOnly();
    public IReadOnlyCollection<ProductImage> Images => images.AsReadOnly();
    private Product() { }
    public Product(
        int itemId,
        int productTypeId,
        string sku,
        string? collection,
        string? subtype,
        string gemConfiguration)
    {
        ItemId = itemId;
        ProductTypeId = productTypeId;
        UpdateDetails(productTypeId, sku, collection, subtype, gemConfiguration);
        IsActive = true;
    }

    public void UpdateDetails(
        int productTypeId,
        string sku,
        string? collection,
        string? subtype,
        string gemConfiguration)
    {
        ProductTypeId = productTypeId;
        Sku = sku.Trim().ToUpperInvariant();
        Collection = string.IsNullOrWhiteSpace(collection) ? null : collection.Trim();
        Subtype = string.IsNullOrWhiteSpace(subtype) ? null : subtype.Trim();
        GemConfiguration = gemConfiguration;
    }

    public void ReplaceMaterials(IEnumerable<ProductRecipeSlotValue> values)
    {
        materials.Clear();
        foreach (ProductRecipeSlotValue value in values)
        {
            materials.Add(new ProductMaterial(Id, value));
        }
    }
}

public sealed record ProductRecipeSlotValue(
    int ItemId,
    int Quantity,
    int SlotTypeId,
    string SlotName,
    decimal EstimatedWeight,
    string WeightUnit,
    decimal WastePercentage,
    bool IsRequired,
    string? Position,
    string? Shape,
    decimal? Length,
    decimal? Width);
