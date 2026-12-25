using DeLaSur.Domain.ReferenceData;
using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Suppliers;

public sealed class Supplier : AuditableEntity
{
    public string Name { get; private set; } = null!;
    public string DocumentType { get; private set; } = null!;
    public string DocumentNumber { get; private set; } = null!;
    public string? ContactName { get; private set; }
    public string? Email { get; private set; }
    public string? Phone { get; private set; }
    public string? Address { get; private set; }
    public string? Notes { get; private set; }
    public IdentityDocumentType? IdentityDocumentType { get; }

    private Supplier() { }

    public Supplier(string name, string documentType, string documentNumber, string? contactName,
        string? email, string? phone, string? address, string? notes)
    {
        Update(name, documentType, documentNumber, contactName, email, phone, address, notes, true);
    }

    public void Update(string name, string documentType, string documentNumber, string? contactName,
        string? email, string? phone, string? address, string? notes, bool isActive)
    {
        Name = name.Trim();
        DocumentType = documentType.Trim().ToUpperInvariant();
        DocumentNumber = documentNumber.Trim();
        ContactName = Normalize(contactName);
        Email = Normalize(email);
        Phone = Normalize(phone);
        Address = Normalize(address);
        Notes = Normalize(notes);
        IsActive = isActive;
    }

    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    public void Deactivate() => IsActive = false;
}
