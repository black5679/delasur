using DeLaSur.Application.Abstractions.Messaging;
namespace DeLaSur.Application.Purchasing.Register;
public sealed record RegisterPurchaseItemCommand(int ItemId, string Name, decimal Length, decimal Height, decimal Width,
    decimal Carat, int Quantity, decimal Price, int MeasurementUnitId = 1);
