using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.ReferenceData;

public abstract class ReferenceType : Entity
{
    public string Code { get; protected set; } = null!;
    public string Name { get; protected set; } = null!;
    public int SortOrder { get; protected set; }
    public bool IsActive { get; protected set; }
    protected ReferenceType() { }
    protected ReferenceType(string code, string name, int sortOrder)
    {
        Code = code; Name = name; SortOrder = sortOrder; IsActive = true;
    }
    public void Update(string name, int sortOrder, bool isActive)
    {
        Name = name.Trim(); SortOrder = sortOrder; IsActive = isActive;
    }
}

public sealed class IdentityDocumentType : ReferenceType { private IdentityDocumentType() { } public IdentityDocumentType(string code, string name, int sortOrder) : base(code, name, sortOrder) { } }
public sealed class VoucherType : ReferenceType { private VoucherType() { } public VoucherType(string code, string name, int sortOrder) : base(code, name, sortOrder) { } }
public sealed class Currency : ReferenceType { private Currency() { } public Currency(string code, string name, int sortOrder) : base(code, name, sortOrder) { } }
public sealed class PaymentTerm : ReferenceType { private PaymentTerm() { } public PaymentTerm(string code, string name, int sortOrder) : base(code, name, sortOrder) { } }
