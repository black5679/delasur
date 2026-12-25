using DeLaSur.Application.Abstractions.Messaging;

namespace DeLaSur.Application.Purchasing.Confirm;

public sealed record ConfirmPurchaseCommand(int PurchaseId) : ICommand;
