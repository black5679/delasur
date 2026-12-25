using DeLaSur.Application.Abstractions.Messaging;

namespace DeLaSur.Application.SlotTypes.Create;

public sealed record CreateSlotTypeCommand(
    string Code, string Name, string MaterialType) : ICommand<int>;
