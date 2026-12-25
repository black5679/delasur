namespace DeLaSur.Application.Purchasing.Get;
public sealed record GetPurchaseResponse(int Id, int SupplierId, string SupplierName, DateTime PurchaseDate,
    string DocumentNumber, string Currency, string Status, decimal Total);
