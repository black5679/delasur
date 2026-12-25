using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Billing;

namespace DeLaSur.Application.Billing.Issue;

public sealed record IssueElectronicInvoiceResponse(
    int Id,
    ElectronicInvoiceStatusCode Status,
    string Message,
    string? DocumentReference);
