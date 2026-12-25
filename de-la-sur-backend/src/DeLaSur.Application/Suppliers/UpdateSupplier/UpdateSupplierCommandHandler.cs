using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Suppliers;
using DeLaSur.SharedKernel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Suppliers;

internal sealed class UpdateSupplierCommandHandler(IApplicationDbContext context) : ICommandHandler<UpdateSupplierCommand>
{
    public async Task<Result> Handle(UpdateSupplierCommand command, CancellationToken cancellationToken)
    {
        Supplier? supplier = await context.Suppliers.SingleOrDefaultAsync(x => x.Id == command.Id, cancellationToken);
        if (supplier is null)
        { return Result.Failure(SupplierErrors.NotFound(command.Id)); }
        string documentType = command.DocumentType.Trim().ToUpperInvariant();
        string documentNumber = command.DocumentNumber.Trim();
        if (await context.Suppliers.AnyAsync(x => x.Id != command.Id && x.DocumentType == documentType && x.DocumentNumber == documentNumber, cancellationToken))
        { return Result.Failure(SupplierErrors.DuplicateDocument); }
        supplier.Update(command.Name, documentType, documentNumber, command.ContactName, command.Email, command.Phone, command.Address, command.Notes, command.IsActive);
        await context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
