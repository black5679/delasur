using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Manufacturing;

public static class ManufacturingErrors
{
    public static Error NotFound(int id) => Error.NotFound("Manufacturing.NotFound", $"Manufacturing order '{id}' was not found.");
    public static Error InvalidState => Error.Conflict("Manufacturing.InvalidState", "The manufacturing order is not in the required state.");
    public static Error InvalidProduct => Error.NotFound("Manufacturing.InvalidProduct", "The selected active product was not found.");
    public static Error InvalidVault => Error.NotFound("Manufacturing.InvalidVault", "The selected active destination vault was not found.");
    public static Error InvalidDestinationVault => Error.Problem(
        "Manufacturing.InvalidDestinationVault",
        "The destination vault must be an active finished-products vault.");
    public static Error InvalidMaterials => Error.Problem("Manufacturing.InvalidMaterials", "One or more selected raw-material stocks are invalid.");
    public static Error RecipeMismatch => Error.Problem(
        "Manufacturing.RecipeMismatch",
        "The selected materials do not match the product recipe and manufacturing quantity.");
    public static Error InsufficientStock(int itemStockId) => Error.Conflict("Manufacturing.InsufficientStock", $"Raw-material stock '{itemStockId}' is insufficient.");
}
