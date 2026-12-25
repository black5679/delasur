using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Inventory;
using DeLaSur.SharedKernel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Vaults;

internal sealed class DeactivateVaultCommandHandler(IApplicationDbContext context) : ICommandHandler<DeactivateVaultCommand>
{
    public async Task<Result> Handle(DeactivateVaultCommand command, CancellationToken cancellationToken)
    {
        Vault? vault = await context.Vaults.SingleOrDefaultAsync(x => x.Id == command.Id, cancellationToken);
        if (vault is null)
        { return Result.Failure(VaultErrors.NotFound(command.Id)); }
        vault.Deactivate();
        await context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
