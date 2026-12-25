using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Billing;

public sealed class ElectronicInvoiceStatus : Entity
{
    public ElectronicInvoiceStatusCode Code { get; private set; }
    public string Name { get; private set; } = null!;
    public int SortOrder { get; private set; }
    public bool IsActive { get; private set; }

    private ElectronicInvoiceStatus() { }

    public ElectronicInvoiceStatus(ElectronicInvoiceStatusCode code, string name, int sortOrder)
    {
        Code = code;
        Name = name.Trim();
        SortOrder = sortOrder;
        IsActive = true;
    }
    public void Update(string name, int sortOrder, bool isActive)
    { Name = name.Trim(); SortOrder = sortOrder; IsActive = isActive; }
}
