using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Products;

public static class SlotTypeErrors
{
    public static Error NotFound(int id) => Error.NotFound("SlotTypes.NotFound", $"Slot type '{id}' was not found.");
    public static Error DuplicateCode => Error.Conflict("SlotTypes.DuplicateCode", "The code already exists.");
    public static Error InUse => Error.Conflict("SlotTypes.InUse", "The slot type is used by a product recipe.");
}
