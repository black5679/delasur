using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.RawMaterials;

public class GemCategory : Entity
{
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public List<GemSubcategory> GemSubcategories { get; private set; } = [];
    public GemCategory() { }
    public GemCategory(string code, string name)
    {
        Code = code;
        Name = name;
        GemSubcategories = [];
    }
}
