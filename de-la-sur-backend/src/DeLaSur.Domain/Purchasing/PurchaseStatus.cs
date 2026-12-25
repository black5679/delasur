using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Purchasing;

public sealed class PurchaseStatus : Entity
{
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public int SortOrder { get; private set; }
    public bool IsActive { get; private set; }

    private PurchaseStatus() { }

    public PurchaseStatus(string code, string name, int sortOrder)
    {
        Code = code.Trim();
        Name = name.Trim();
        SortOrder = sortOrder;
        IsActive = true;
    }
    public void Update(string name, int sortOrder, bool isActive)
    {
        Name = name.Trim(); SortOrder = sortOrder; IsActive = isActive;
    }
}
