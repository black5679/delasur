using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Inventory;
using DeLaSur.SharedKernel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Vaults;

internal sealed class GetVaultsQueryHandler(IApplicationDbContext context) : IQueryHandler<GetVaultsQuery, IReadOnlyList<VaultResponse>>
{
    public async Task<Result<IReadOnlyList<VaultResponse>>> Handle(GetVaultsQuery query, CancellationToken cancellationToken) =>
        await context.Vaults.AsNoTracking().OrderBy(x => x.Name).Select(x => new VaultResponse(
            x.Id, x.VaultTypeId, x.VaultType!.Code, x.VaultType.Name, x.Name, x.IsActive,
            x.ItemStocks.Sum(stock => stock.Stock), x.ItemStocks.Count)).ToListAsync(cancellationToken);
}
