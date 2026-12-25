using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Suppliers;
using DeLaSur.SharedKernel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Suppliers;

internal sealed class GetSuppliersQueryHandler(IApplicationDbContext context) : IQueryHandler<GetSuppliersQuery, IEnumerable<SupplierResponse>>
{
    public async Task<Result<IEnumerable<SupplierResponse>>> Handle(GetSuppliersQuery query, CancellationToken cancellationToken) =>
        await context.Suppliers.AsNoTracking().OrderBy(x => x.Name)
            .Select(x => new SupplierResponse(x.Id, x.Name, x.DocumentType, x.DocumentNumber, x.ContactName, x.Email, x.Phone, x.Address, x.Notes, x.IsActive))
            .ToListAsync(cancellationToken);
}
