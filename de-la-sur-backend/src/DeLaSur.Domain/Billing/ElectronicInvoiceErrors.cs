using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Billing;

public static class ElectronicInvoiceErrors
{
    public static Error AlreadyExists(string series, int number) => Error.Conflict(
        "Billing.InvoiceAlreadyExists",
        $"The electronic invoice '{series}-{number}' already exists or is being processed.");

    public static Error ProviderUnavailable => Error.Problem(
        "Billing.ProviderUnavailable",
        "The electronic invoice provider could not process the request.");

    public static Error NotFound(int invoiceId) => Error.NotFound(
        "Billing.InvoiceNotFound",
        $"The electronic invoice with Id = '{invoiceId}' was not found.");
}
