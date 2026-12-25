using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.RawMaterials;

public class GemSubcategory : Entity
{
    public int GemCategoryId { get; private set; }
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public GemCategory? GemCategory { get; }
    public GemSubcategory() { }
    public GemSubcategory(int gemCategoryId, string code, string name)
    {
        GemCategoryId = gemCategoryId;
        Code = code;
        Name = name;
    }
}
