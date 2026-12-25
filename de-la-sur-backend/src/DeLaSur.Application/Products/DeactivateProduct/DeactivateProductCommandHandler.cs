using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Catalog;
using DeLaSur.Domain.Products;
using DeLaSur.SharedKernel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Products;

internal sealed class DeactivateProductCommandHandler(IApplicationDbContext context)
    : ICommandHandler<DeactivateProductCommand>
{
    public async Task<Result> Handle(
        DeactivateProductCommand command, CancellationToken cancellationToken)
    {
        Product? product = await context.Products.Include(x => x.Item)
            .SingleOrDefaultAsync(x => x.Id == command.Id, cancellationToken);
        if (product is null)
        {
            return Result.Failure(ProductErrors.NotFound(command.Id));
        }
        product.IsActive = false;
        product.Item!.IsActive = false;
        await context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
