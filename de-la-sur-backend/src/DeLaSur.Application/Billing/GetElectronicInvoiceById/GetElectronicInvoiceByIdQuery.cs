using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Billing;

namespace DeLaSur.Application.Billing.Get;

public sealed record GetElectronicInvoiceByIdQuery(int Id) : IQuery<ElectronicInvoiceResponse>;

