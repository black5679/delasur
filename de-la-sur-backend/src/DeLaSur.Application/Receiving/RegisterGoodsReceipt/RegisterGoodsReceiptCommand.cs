using DeLaSur.Application.Abstractions.Messaging;

namespace DeLaSur.Application.Receiving.Register;

public sealed record RegisterGoodsReceiptCommand(int PurchaseId, List<RegisterGoodsReceiptItemCommand> Items) : ICommand;
