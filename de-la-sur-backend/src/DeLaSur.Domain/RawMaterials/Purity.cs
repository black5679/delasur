using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.RawMaterials;

public class Purity : Entity
{
    public int MetalSubcategoryId { get; private set; }
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public MetalSubcategory? MetalSubcategory { get; }
    public Purity() { }
    public Purity(int metalSubcategoryId, string code, string name)
    {
        MetalSubcategoryId = metalSubcategoryId;
        Code = code;
        Name = name;
    }
}
