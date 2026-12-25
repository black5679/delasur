using DeLaSur.Application.Abstractions.Messaging;

namespace DeLaSur.Application.Pricing.Set;

public sealed record SetItemStockPriceCommand(int ItemStockId, decimal Amount, string Currency) : ICommand<SetItemStockPriceResponse>;

