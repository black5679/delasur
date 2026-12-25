using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Products;

public sealed class ProductType : AuditableEntity
{
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    private ProductType() { }
    public ProductType(string code, string name) => Update(code, name, true);
    public void Update(string code, string name, bool isActive)
    {
        Code = code.Trim().ToUpperInvariant();
        Name = name.Trim();
        IsActive = isActive;
    }
}
