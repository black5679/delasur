using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Billing;

namespace DeLaSur.Application.Sales.Register;

public sealed record RegisterSaleCommand(
    ElectronicInvoiceType InvoiceType,
    string Series,
    int Number,
    string CustomerDocumentNumber,
    string CustomerName,
    List<RegisterSaleItemCommand> Items,
    string? PaymentReference = null) : ICommand<RegisterSaleResponse>;

