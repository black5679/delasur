using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Sales.Register;
using DeLaSur.Domain.Billing;

namespace DeLaSur.Application.Sales.StoreCheckout;

public sealed record StoreCheckoutItemCommand(int ItemStockId, int Quantity);
