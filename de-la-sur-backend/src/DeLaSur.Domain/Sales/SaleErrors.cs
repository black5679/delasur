using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Sales;

public static class SaleErrors
{
    public static Error InvalidRequest() => Error.Failure(
        "Sales.InvalidRequest",
        "The sale request is invalid.");

    public static Error InsufficientStock(int itemStockId) => Error.Conflict(
        "Sales.InsufficientStock",
        $"The stock record with Id = '{itemStockId}' does not have enough available quantity.");
}
