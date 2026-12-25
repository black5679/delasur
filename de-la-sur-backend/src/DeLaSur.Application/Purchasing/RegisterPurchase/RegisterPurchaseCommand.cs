using DeLaSur.Application.Abstractions.Messaging;
namespace DeLaSur.Application.Purchasing.Register;
public sealed record RegisterPurchaseCommand(int SupplierId, DateTime PurchaseDate, string DocumentType,
    string DocumentNumber, string Currency, decimal ExchangeRate, string PaymentTerm, DateTime? DueDate,
    DateTime? ExpectedDeliveryDate, string Status, string? Notes, decimal Discount, decimal Tax,
    decimal OtherCosts, List<RegisterPurchaseItemCommand> Items) : ICommand;
