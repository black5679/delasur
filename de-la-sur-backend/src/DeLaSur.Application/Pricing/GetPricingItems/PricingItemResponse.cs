using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Pricing.Get;

public sealed record PricingItemResponse(
    int ItemStockId,
    string Name,
    string VaultName,
    int Stock,
    decimal? Amount,
    string? Currency);
