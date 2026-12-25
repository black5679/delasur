using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Products;

public static class ProductErrors
{
    public static Error NotFound(int id) => Error.NotFound("Products.NotFound", $"Product '{id}' was not found.");
    public static Error DuplicateName => Error.Conflict("Products.DuplicateName", "A product with this name already exists.");
    public static Error DuplicateSku => Error.Conflict("Products.DuplicateSku", "A product with this SKU already exists.");
    public static Error InUse(int id) => Error.Conflict("Products.InUse", $"Product '{id}' has inventory or manufacturing history and cannot be deleted.");
    public static Error InvalidMaterials => Error.Problem(
        "Products.InvalidMaterials",
        "The recipe must contain valid gems or metals.");
    public static Error GeneratedNameTooLong => Error.Problem(
        "Products.GeneratedNameTooLong",
        "The name generated from the recipe exceeds 100 characters.");
    public static Error ImageNotFound(int id) => Error.NotFound(
        "ProductImages.NotFound", $"Product image '{id}' was not found.");
    public static Error ImageLimit => Error.Problem(
        "ProductImages.Limit", "A product can have at most six images.");
}
