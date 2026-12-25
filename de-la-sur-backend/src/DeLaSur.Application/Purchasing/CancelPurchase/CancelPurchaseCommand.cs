using DeLaSur.Application.Abstractions.Messaging;

namespace DeLaSur.Application.Purchasing.Cancel;

public sealed record CancelPurchaseCommand(int PurchaseId) : ICommand;
