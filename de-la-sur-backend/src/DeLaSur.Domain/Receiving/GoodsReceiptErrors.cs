using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Receiving;

public static class GoodsReceiptErrors
{
    public static Error NotFound(int goodsReceiptId) => Error.NotFound(
        "Receiving.NotFound",
        $"The Goods Receipt with the Id = '{goodsReceiptId}' was not found");

    public static Error InvalidRequest() => Error.Failure(
        "Receiving.InvalidRequest",
        "The goods receipt request is invalid.");
}
