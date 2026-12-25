using DeLaSur.Application.Abstractions.Messaging;

namespace DeLaSur.Application.Pricing.Set;

public sealed record SetItemStockPriceResponse(int Id, int ItemStockId, decimal Amount, string Currency);
