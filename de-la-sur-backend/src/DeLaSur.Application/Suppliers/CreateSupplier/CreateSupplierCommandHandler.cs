using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Suppliers;
using DeLaSur.SharedKernel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Suppliers;

internal sealed class CreateSupplierCommandHandler(IApplicationDbContext context) : ICommandHandler<CreateSupplierCommand, int>
{
    public async Task<Result<int>> Handle(CreateSupplierCommand command, CancellationToken cancellationToken)
    {
        string documentType = command.DocumentType.Trim().ToUpperInvariant();
        string documentNumber = command.DocumentNumber.Trim();
        if (await context.Suppliers.AnyAsync(x => x.DocumentType == documentType && x.DocumentNumber == documentNumber, cancellationToken))
        {
            return Result.Failure<int>(SupplierErrors.DuplicateDocument);
        }
        var supplier = new Supplier(command.Name, documentType, documentNumber, command.ContactName, command.Email, command.Phone, command.Address, command.Notes);
        context.Suppliers.Add(supplier);
        await context.SaveChangesAsync(cancellationToken);
        return supplier.Id;
    }
}
