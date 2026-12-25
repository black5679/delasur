using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Billing;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Billing.Get;

public sealed record GetElectronicInvoicesQuery(int Page = 1, int PageSize = 10, string? Search = null, DateTime? Date = null, int? StatusId = null) : IQuery<PagedResponse<ElectronicInvoiceListResponse>>;

