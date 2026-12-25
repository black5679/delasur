using DeLaSur.Application.Abstractions.Messaging;
namespace DeLaSur.Application.Purchasing.Update;
public sealed record UpdatePurchaseItemCommand(int ItemId, string Name, decimal Length, decimal Height, decimal Width,
    decimal Carat, int Quantity, decimal Price, int MeasurementUnitId = 1);
