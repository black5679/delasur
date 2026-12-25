using DeLaSur.Application.Abstractions.Messaging;

namespace DeLaSur.Application.Manufacturing.Cancel;

public sealed record CancelManufacturingOrderCommand(int Id) : ICommand;
