using DeLaSur.Application.Abstractions.Messaging;
namespace DeLaSur.Application.Purchasing.Update;
public sealed record UpdatePurchaseCommand(int PurchaseId, int SupplierId, DateTime PurchaseDate, string DocumentType,
    string DocumentNumber, string Currency, decimal ExchangeRate, string PaymentTerm, DateTime? DueDate,
    DateTime? ExpectedDeliveryDate, string Status, string? Notes, decimal Discount, decimal Tax,
    decimal OtherCosts, List<UpdatePurchaseItemCommand> Items) : ICommand;
