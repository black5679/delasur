using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.SharedKernel;
using DeLaSur.Domain.Purchasing;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Receiving.Get;

public sealed record PendingPurchaseItemResponse(
    int ItemId, string Name, int PurchasedQuantity, int ReceivedQuantity,
    int PendingQuantity, decimal Price, int PurchaseItemId,
    decimal Length, decimal Width, decimal Height, decimal Carat, string MeasurementUnitSymbol);
