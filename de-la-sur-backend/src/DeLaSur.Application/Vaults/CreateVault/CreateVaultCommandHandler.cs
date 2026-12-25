using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Inventory;
using DeLaSur.SharedKernel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Vaults;

internal sealed class CreateVaultCommandHandler(IApplicationDbContext context) : ICommandHandler<CreateVaultCommand, int>
{
    public async Task<Result<int>> Handle(CreateVaultCommand command, CancellationToken cancellationToken)
    {
        if (!await context.VaultTypes.AnyAsync(x => x.Id == command.VaultTypeId, cancellationToken))
        { return Result.Failure<int>(VaultErrors.TypeNotFound(command.VaultTypeId)); }
        string name = command.Name.Trim();
        if (await context.Vaults.AnyAsync(x => x.Name == name, cancellationToken))
        { return Result.Failure<int>(VaultErrors.DuplicateName); }
        var vault = new Vault(command.VaultTypeId, name);
        context.Vaults.Add(vault);
        await context.SaveChangesAsync(cancellationToken);
        return vault.Id;
    }
}
