using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Billing;

namespace DeLaSur.Application.Sales.Register;

public sealed record RegisterSaleResponse(
    int Id,
    decimal Subtotal,
    decimal TaxTotal,
    decimal Total,
    int InvoiceId,
    ElectronicInvoiceStatusCode InvoiceStatus);
