using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Inventory;
using DeLaSur.SharedKernel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Vaults;

internal sealed class GetVaultByIdQueryHandler(IApplicationDbContext context) : IQueryHandler<GetVaultByIdQuery, VaultResponse>
{
    public async Task<Result<VaultResponse>> Handle(GetVaultByIdQuery query, CancellationToken cancellationToken)
    {
        VaultResponse? vault = await context.Vaults.AsNoTracking().Where(x => x.Id == query.Id)
            .Select(x => new VaultResponse(x.Id, x.VaultTypeId, x.VaultType!.Code, x.VaultType.Name, x.Name,
                x.IsActive, x.ItemStocks.Sum(stock => stock.Stock), x.ItemStocks.Count))
            .SingleOrDefaultAsync(cancellationToken);
        return vault is null ? Result.Failure<VaultResponse>(VaultErrors.NotFound(query.Id)) : vault;
    }
}
