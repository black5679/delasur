namespace DeLaSur.Application.Products;

public sealed record ProductMaterialInput(
    int ItemId, int Quantity, int SlotTypeId, string SlotName,
    decimal EstimatedWeight, string WeightUnit, decimal WastePercentage,
    bool IsRequired, string? Position, string? Shape, decimal? Length, decimal? Width);
