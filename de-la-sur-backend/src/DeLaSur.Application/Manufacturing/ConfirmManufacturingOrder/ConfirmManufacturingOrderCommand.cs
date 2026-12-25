using DeLaSur.Application.Abstractions.Messaging;

namespace DeLaSur.Application.Manufacturing.Confirm;

public sealed record ConfirmManufacturingOrderCommand(int Id) : ICommand;
