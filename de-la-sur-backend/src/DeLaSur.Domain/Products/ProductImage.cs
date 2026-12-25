using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Products;

public sealed class ProductImage : Entity
{
    public int ProductId { get; private set; }
    public string FileName { get; private set; } = null!;
    public string ContentType { get; private set; } = null!;
    public string? StorageKey { get; private set; }
    public byte[]? Data { get; private set; }
    public bool IsPrimary { get; private set; }
    public int SortOrder { get; private set; }
    public Product? Product { get; }

    private ProductImage() { }

    public ProductImage(int productId, string fileName, string contentType, string storageKey, bool isPrimary, int sortOrder)
    {
        ProductId = productId;
        FileName = fileName;
        ContentType = contentType;
        StorageKey = storageKey;
        Data = null;
        IsPrimary = isPrimary;
        SortOrder = sortOrder;
    }

    public void SetPrimary(bool value) => IsPrimary = value;

    public void MoveToStorage(string storageKey)
    {
        StorageKey = storageKey;
        Data = null;
    }
}
