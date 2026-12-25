using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.SharedKernel;
using DeLaSur.Domain.Purchasing;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Receiving.Get;

public sealed record GetPendingPurchasesQuery : IQuery<IReadOnlyList<PendingPurchaseResponse>>;
