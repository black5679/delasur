using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Billing;
using DeLaSur.Domain.Sales;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Sales.Get;

public sealed record SaleResponse(
    int Id,
    DateTime SaleDate,
    string CustomerDocumentNumber,
    string CustomerName,
    decimal Total,
    string? PaymentReference,
    int ItemCount,
    int? InvoiceId,
    int? InvoiceStatusId,
    string? InvoiceStatusName,
    ElectronicInvoiceStatusCode? InvoiceStatus);
