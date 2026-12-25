using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Suppliers;

public static class SupplierErrors
{
    public static Error NotFound(int id) => Error.NotFound("Suppliers.NotFound", $"Supplier '{id}' was not found.");
    public static Error DuplicateDocument => Error.Conflict("Suppliers.DuplicateDocument", "A supplier with this document already exists.");
    public static Error HasPurchases(int id) => Error.Conflict("Suppliers.HasPurchases", $"Supplier '{id}' has purchases and cannot be deleted.");
}
