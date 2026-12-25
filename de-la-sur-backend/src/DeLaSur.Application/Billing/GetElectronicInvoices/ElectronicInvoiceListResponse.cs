using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Billing;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Billing.Get;

public sealed record ElectronicInvoiceListResponse(
    int Id,
    int? SaleId,
    ElectronicInvoiceType Type,
    string Series,
    int Number,
    string CustomerDocumentNumber,
    string CustomerName,
    decimal Total,
    ElectronicInvoiceStatusCode Status,
    string Message,
    string? DocumentReference,
    DateTime CreatedAt);
