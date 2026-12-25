using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.RawMaterials;

public class MetalCategory : Entity
{
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public List<MetalSubcategory> MetalSubcategories { get; private set; } = [];
    public MetalCategory() { }
    public MetalCategory(string code, string name)
    {
        Code = code;
        Name = name;
        MetalSubcategories = [];
    }
}
