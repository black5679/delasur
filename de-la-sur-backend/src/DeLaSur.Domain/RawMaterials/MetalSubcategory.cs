using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.RawMaterials;

public class MetalSubcategory : Entity
{
    public int MetalCategoryId { get; private set; }
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public MetalCategory? MetalCategory { get; }
    public List<Metal> Metals { get; private set; } = [];
    public List<Purity> Purities { get; private set; } = [];
    public MetalSubcategory() { }
    public MetalSubcategory(int metalCategoryId, string code, string name)
    {
        MetalCategoryId = metalCategoryId;
        Code = code;
        Name = name;
    }
}
