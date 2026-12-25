using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Complaints;

public sealed class ComplaintStatus : Entity
{
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public int SortOrder { get; private set; }
    public bool IsFinal { get; private set; }
    public bool IsActive { get; private set; }
    private ComplaintStatus() { }
    public ComplaintStatus(string code, string name, int sortOrder, bool isFinal)
    {
        Code = code; Name = name; SortOrder = sortOrder; IsFinal = isFinal; IsActive = true;
    }
    public void Update(string name, int sortOrder, bool isFinal, bool isActive)
    {
        Name = name.Trim(); SortOrder = sortOrder; IsFinal = isFinal; IsActive = isActive;
    }
}

public enum ComplaintType { Claim = 1, Complaint = 2 }
public enum ComplaintGoodType { Product = 1, Service = 2 }
