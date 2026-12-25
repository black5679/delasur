using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Billing;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Billing.Get;

internal sealed class GetElectronicInvoiceByIdQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetElectronicInvoiceByIdQuery, ElectronicInvoiceResponse>
{
    public async Task<Result<ElectronicInvoiceResponse>> Handle(
        GetElectronicInvoiceByIdQuery query,
        CancellationToken cancellationToken)
    {
        ElectronicInvoice? invoice = await context.ElectronicInvoices
            .SingleOrDefaultAsync(invoice => invoice.Id == query.Id, cancellationToken);

        if (invoice is null)
        {
            return Result.Failure<ElectronicInvoiceResponse>(ElectronicInvoiceErrors.NotFound(query.Id));
        }

        return new ElectronicInvoiceResponse(
            invoice.Id,
            invoice.SaleId,
            invoice.Status,
            invoice.ProviderMessage,
            invoice.ProviderDocumentReference);
    }
}
