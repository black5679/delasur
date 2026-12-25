using DeLaSur.SharedKernel;

namespace DeLaSur.Application.RawMaterials;

public static class RawMaterialErrors
{
    public static Error InvalidCatalog => Error.Failure(
        "RawMaterials.InvalidCatalog", "The selected raw-material catalogs are invalid.");
    public static Error DuplicateName => Error.Conflict(
        "RawMaterials.DuplicateName", "A catalog item with the same name already exists.");
}