using DeLaSur.Application.Abstractions.Messaging;

namespace DeLaSur.Application.Manufacturing.Get;

public sealed record GetManufacturingOrdersQuery(int Page = 1, int PageSize = 10, string? Search = null, string? Status = null) : IQuery<DeLaSur.Application.Abstractions.Data.PagedResponse<ManufacturingOrderResponse>>;
