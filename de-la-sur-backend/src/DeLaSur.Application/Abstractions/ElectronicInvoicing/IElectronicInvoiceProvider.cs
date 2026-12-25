using DeLaSur.Domain.Billing;

namespace DeLaSur.Application.Abstractions.ElectronicInvoicing;

public interface IElectronicInvoiceProvider
{
    Task<ElectronicInvoiceSubmission> ConsultAsync(
        ElectronicInvoiceType type, string series, int number, CancellationToken cancellationToken);

    Task<ElectronicInvoiceSubmission> SubmitAsync(
        ElectronicInvoiceSubmissionRequest request,
        CancellationToken cancellationToken);
}

public sealed record ElectronicInvoiceSubmissionRequest(
    ElectronicInvoiceType Type,
    string Series,
    int Number,
    string CustomerDocumentNumber,
    string CustomerName,
    decimal Total,
    decimal TaxTotal,
    IReadOnlyCollection<ElectronicInvoiceLine> Items);

public sealed record ElectronicInvoiceLine(int ItemId, string Name, int Quantity, decimal UnitPrice);

public sealed record ElectronicInvoiceSubmission(
    ElectronicInvoiceStatusCode Status,
    string Message,
    string? DocumentReference);
