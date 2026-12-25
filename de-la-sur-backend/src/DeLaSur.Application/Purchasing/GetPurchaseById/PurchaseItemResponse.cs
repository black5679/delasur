namespace DeLaSur.Application.Purchasing.Get;

public sealed record PurchaseItemResponse(int ItemId, string Name, decimal Length, decimal Width, decimal Height,
    decimal Carat, int Quantity, decimal Price, decimal Subtotal, int MeasurementUnitId);
