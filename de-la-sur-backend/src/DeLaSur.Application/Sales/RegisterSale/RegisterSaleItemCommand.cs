using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Billing;

namespace DeLaSur.Application.Sales.Register;

public sealed record RegisterSaleItemCommand(int ItemStockId, int Quantity, decimal? UnitPrice = null);
