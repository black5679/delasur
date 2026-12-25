namespace DeLaSur.Application.SlotTypes.Get;

public sealed record SlotTypeResponse(
    int Id, string Code, string Name, string MaterialType, bool IsActive);
