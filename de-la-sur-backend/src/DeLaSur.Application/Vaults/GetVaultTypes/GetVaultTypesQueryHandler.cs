using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Inventory;
using DeLaSur.SharedKernel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Vaults;

internal sealed class GetVaultTypesQueryHandler(IApplicationDbContext context) : IQueryHandler<GetVaultTypesQuery, IReadOnlyList<VaultTypeResponse>>
{
    public async Task<Result<IReadOnlyList<VaultTypeResponse>>> Handle(GetVaultTypesQuery query, CancellationToken cancellationToken) =>
        await context.VaultTypes.AsNoTracking().OrderBy(x => x.Name)
            .Select(x => new VaultTypeResponse(x.Id, x.Code, x.Name)).ToListAsync(cancellationToken);
}
