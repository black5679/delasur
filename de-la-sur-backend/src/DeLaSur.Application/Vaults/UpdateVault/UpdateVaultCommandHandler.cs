using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Inventory;
using DeLaSur.SharedKernel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Vaults;

internal sealed class UpdateVaultCommandHandler(IApplicationDbContext context) : ICommandHandler<UpdateVaultCommand>
{
    public async Task<Result> Handle(UpdateVaultCommand command, CancellationToken cancellationToken)
    {
        Vault? vault = await context.Vaults.SingleOrDefaultAsync(x => x.Id == command.Id, cancellationToken);
        if (vault is null)
        { return Result.Failure(VaultErrors.NotFound(command.Id)); }
        if (!await context.VaultTypes.AnyAsync(x => x.Id == command.VaultTypeId, cancellationToken))
        { return Result.Failure(VaultErrors.TypeNotFound(command.VaultTypeId)); }
        string name = command.Name.Trim();
        if (await context.Vaults.AnyAsync(x => x.Id != command.Id && x.Name == name, cancellationToken))
        { return Result.Failure(VaultErrors.DuplicateName); }
        vault.Update(command.VaultTypeId, name, command.IsActive);
        await context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
