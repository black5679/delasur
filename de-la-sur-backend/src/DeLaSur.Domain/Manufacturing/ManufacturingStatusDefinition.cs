using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Manufacturing;

public sealed class ManufacturingStatusDefinition : Entity
{
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public int SortOrder { get; private set; }
    public bool IsActive { get; private set; }
    private ManufacturingStatusDefinition() { }
    public ManufacturingStatusDefinition(string code, string name, int sortOrder)
    { Code = code; Update(name, sortOrder, true); }
    public void Update(string name, int sortOrder, bool isActive)
    { Name = name.Trim(); SortOrder = sortOrder; IsActive = isActive; }
}
