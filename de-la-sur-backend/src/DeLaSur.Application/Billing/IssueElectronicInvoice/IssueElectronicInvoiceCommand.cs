using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Billing;

namespace DeLaSur.Application.Billing.Issue;

public sealed record IssueElectronicInvoiceCommand(
    ElectronicInvoiceType Type,
    string Series,
    int Number,
    string CustomerDocumentNumber,
    string CustomerName,
    decimal Total,
    decimal TaxTotal) : ICommand<IssueElectronicInvoiceResponse>;

