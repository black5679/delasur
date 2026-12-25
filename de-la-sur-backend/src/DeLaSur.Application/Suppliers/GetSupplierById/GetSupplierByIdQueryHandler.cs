using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Suppliers;
using DeLaSur.SharedKernel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Suppliers;

internal sealed class GetSupplierByIdQueryHandler(IApplicationDbContext context) : IQueryHandler<GetSupplierByIdQuery, SupplierResponse>
{
    public async Task<Result<SupplierResponse>> Handle(GetSupplierByIdQuery query, CancellationToken cancellationToken)
    {
        SupplierResponse? value = await context.Suppliers.AsNoTracking().Where(x => x.Id == query.Id)
            .Select(x => new SupplierResponse(x.Id, x.Name, x.DocumentType, x.DocumentNumber, x.ContactName, x.Email, x.Phone, x.Address, x.Notes, x.IsActive))
            .SingleOrDefaultAsync(cancellationToken);
        return value is null ? Result.Failure<SupplierResponse>(SupplierErrors.NotFound(query.Id)) : value;
    }
}
