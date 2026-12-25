using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Billing;

namespace DeLaSur.Application.Billing.Get;

public sealed record ElectronicInvoiceResponse(
    int Id,
    int? SaleId,
    ElectronicInvoiceStatusCode Status,
    string Message,
    string? DocumentReference);
