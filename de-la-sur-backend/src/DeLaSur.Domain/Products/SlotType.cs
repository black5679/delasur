using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Products;

public sealed class SlotType : AuditableEntity
{
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string MaterialType { get; private set; } = null!;
    public MaterialType? MaterialTypeReference { get; }
    private SlotType() { }
    public SlotType(string code, string name, string materialType) =>
        Update(code, name, materialType, true);
    public void Update(string code, string name, string materialType, bool isActive)
    {
        Code = code.Trim().ToUpperInvariant();
        Name = name.Trim();
        MaterialType = materialType;
        IsActive = isActive;
    }
    public void Deactivate() => IsActive = false;
}
