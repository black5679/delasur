namespace DeLaSur.Application.Purchasing.Get;

public sealed record GetPurchaseByIdResponse(int Id, int SupplierId, string SupplierName, DateTime PurchaseDate,
    string DocumentType, string DocumentNumber, string Currency, decimal ExchangeRate, string PaymentTerm,
    DateTime? DueDate, DateTime? ExpectedDeliveryDate, string Status, string? Notes, decimal Subtotal,
    decimal Discount, decimal Tax, decimal OtherCosts, decimal Total, IReadOnlyCollection<PurchaseItemResponse> Items);
