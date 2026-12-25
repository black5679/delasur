using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Suppliers;
using DeLaSur.SharedKernel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Suppliers;

internal sealed class DeactivateSupplierCommandHandler(IApplicationDbContext context) : ICommandHandler<DeactivateSupplierCommand>
{
    public async Task<Result> Handle(DeactivateSupplierCommand command, CancellationToken cancellationToken)
    {
        Supplier? supplier = await context.Suppliers.SingleOrDefaultAsync(x => x.Id == command.Id, cancellationToken);
        if (supplier is null)
        { return Result.Failure(SupplierErrors.NotFound(command.Id)); }
        supplier.Deactivate();
        await context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
