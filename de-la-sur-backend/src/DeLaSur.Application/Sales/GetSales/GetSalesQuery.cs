using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Billing;
using DeLaSur.Domain.Sales;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Sales.Get;

public sealed record GetSalesQuery(int Page = 1, int PageSize = 10, string? Search = null, DateTime? Date = null, int? StatusId = null) : IQuery<PagedResponse<SaleResponse>>;
