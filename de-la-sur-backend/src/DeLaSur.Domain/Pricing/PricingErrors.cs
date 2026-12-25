using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Pricing;

public static class PricingErrors
{
    public static Error StockNotFound(int itemStockId) => Error.NotFound(
        "Pricing.StockNotFound",
        $"The stock record with Id = '{itemStockId}' was not found.");

    public static Error PriceNotConfigured(int itemStockId) => Error.Failure(
        "Pricing.PriceNotConfigured",
        $"The stock record with Id = '{itemStockId}' does not have a configured price.");
}
