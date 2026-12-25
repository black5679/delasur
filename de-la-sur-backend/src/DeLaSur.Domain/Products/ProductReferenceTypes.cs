using DeLaSur.Domain.ReferenceData;

namespace DeLaSur.Domain.Products;

public sealed class ProductCollection : ReferenceType { private ProductCollection() { } public ProductCollection(string code, string name, int order) : base(code, name, order) { } }
public sealed class GemConfigurationType : ReferenceType { private GemConfigurationType() { } public GemConfigurationType(string code, string name, int order) : base(code, name, order) { } }
public sealed class WeightUnit : ReferenceType { private WeightUnit() { } public WeightUnit(string code, string name, int order) : base(code, name, order) { } }
public sealed class MaterialShape : ReferenceType { private MaterialShape() { } public MaterialShape(string code, string name, int order) : base(code, name, order) { } }
public sealed class MaterialPosition : ReferenceType { private MaterialPosition() { } public MaterialPosition(string code, string name, int order) : base(code, name, order) { } }
public sealed class MaterialType : ReferenceType { private MaterialType() { } public MaterialType(string code, string name, int order) : base(code, name, order) { } }

public sealed class ProductSubtype : ReferenceType
{
    public int ProductTypeId { get; private set; }
    public ProductType? ProductType { get; }
    private ProductSubtype() { }
    public ProductSubtype(int productTypeId, string code, string name, int order) : base(code, name, order) => ProductTypeId = productTypeId;
    public void UpdateSubtype(int productTypeId, string name, int order, bool isActive)
    {
        ProductTypeId = productTypeId; Update(name, order, isActive);
    }
}
