using DeLaSur.Application.Abstractions.Messaging;

namespace DeLaSur.Application.SlotTypes.Deactivate;

public sealed record DeactivateSlotTypeCommand(int Id) : ICommand;
