using DeLaSur.Application.Abstractions.Messaging;

namespace DeLaSur.Application.SlotTypes.Update;

public sealed record UpdateSlotTypeCommand(
    int Id, string Code, string Name, string MaterialType, bool IsActive) : ICommand;
