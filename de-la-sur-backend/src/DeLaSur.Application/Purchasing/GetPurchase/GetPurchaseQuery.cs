using System;
using System;
using System.Collections.Generic;
using System.Text;
using DeLaSur.Application.Abstractions.Messaging;

namespace DeLaSur.Application.Purchasing.Get;

public sealed record GetPurchaseQuery(int Page = 1, int PageSize = 10, string? Search = null, DateTime? DateFrom = null, DateTime? DateTo = null, string? Status = null) : IQuery<DeLaSur.Application.Abstractions.Data.PagedResponse<GetPurchaseResponse>>;
