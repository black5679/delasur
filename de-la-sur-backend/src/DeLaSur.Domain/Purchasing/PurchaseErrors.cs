using System;
using System.Collections.Generic;
using System.Text;
using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Purchasing;

public static class PurchaseErrors
{
    public static Error NotFound(int purchaseId) => Error.NotFound(
    "Purchasing.NotFound",
    $"The Purchase with the Id = '{purchaseId}' was not found");

    public static Error AlreadyReceived(int purchaseId) => Error.Conflict(
        "Purchasing.AlreadyReceived",
        $"The Purchase with the Id = '{purchaseId}' has goods receipts and cannot be changed.");
    public static Error SupplierNotFound(int supplierId) => Error.NotFound("Purchasing.SupplierNotFound", $"Active supplier '{supplierId}' was not found.");
    public static Error CannotConfirm(int purchaseId) => Error.Conflict(
        "Purchasing.CannotConfirm",
        $"The Purchase with the Id = '{purchaseId}' is not pending and cannot be confirmed.");
}
