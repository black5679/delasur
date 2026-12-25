using System.Net;
using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Email;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Complaints;
using DeLaSur.SharedKernel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DeLaSur.Application.Complaints;

internal sealed class TrackComplaintQueryHandler(IApplicationDbContext context) : IQueryHandler<TrackComplaintQuery, ComplaintTrackingResponse>
{
    public async Task<Result<ComplaintTrackingResponse>> Handle(TrackComplaintQuery q, CancellationToken cancellationToken)
    {
        string code = q.Code.Trim().ToUpperInvariant();
        ComplaintTrackingResponse? value = await context.Complaints.AsNoTracking().Where(x => x.Code == code && x.DocumentNumber == q.DocumentNumber.Trim())
            .Select(x => new ComplaintTrackingResponse(x.Code!, x.CreatedAt,
                x.Type == ComplaintType.Claim ? "Claim" : "Complaint", x.Status, x.ProviderResponse, x.RespondedAt))
            .SingleOrDefaultAsync(cancellationToken);
        return value is null ? Result.Failure<ComplaintTrackingResponse>(Error.NotFound("Complaints.NotFound", "No se encontró una hoja con esos datos.")) : value;
    }
}
