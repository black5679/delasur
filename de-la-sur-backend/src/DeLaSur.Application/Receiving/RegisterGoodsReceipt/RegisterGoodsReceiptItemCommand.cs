using DeLaSur.Application.Abstractions.Messaging;

namespace DeLaSur.Application.Receiving.Register;

public sealed record RegisterGoodsReceiptItemCommand(int ItemId, int VaultId, int Quantity, decimal Price, int? PurchaseItemId = null);
