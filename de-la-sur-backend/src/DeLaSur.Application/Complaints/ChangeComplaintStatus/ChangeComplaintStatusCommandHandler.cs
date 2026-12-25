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

internal sealed class ChangeComplaintStatusCommandHandler(IApplicationDbContext context, IEmailSender emailSender,
    ILogger<ChangeComplaintStatusCommandHandler> logger) : ICommandHandler<ChangeComplaintStatusCommand>
{
    public async Task<Result> Handle(ChangeComplaintStatusCommand command, CancellationToken cancellationToken)
    {
        Complaint? complaint = await context.Complaints.SingleOrDefaultAsync(x => x.Id == command.Id, cancellationToken);
        if (complaint is null)
        {
            return Result.Failure(Error.NotFound("Complaints.NotFound", "No se encontró el reclamo."));
        }

        ComplaintStatus? status = await context.ComplaintStatuses.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Code == command.Status && x.IsActive, cancellationToken);
        if (status is null)
        {
            return Result.Failure(Error.NotFound("Complaints.StatusNotFound", "El estado no existe."));
        }

        complaint.ChangeStatus(status.Code);
        await context.SaveChangesAsync(cancellationToken);
        try
        {
            await emailSender.SendAsync(complaint.Email, $"Actualización de tu Hoja de Reclamación {complaint.Code}",
                $"<h2>Estado actualizado</h2><p>Tu solicitud ahora se encuentra en estado <strong>{WebUtility.HtmlEncode(status.Name)}</strong>.</p><p>Código: <strong>{WebUtility.HtmlEncode(complaint.Code)}</strong></p>", cancellationToken);
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "No se pudo notificar el estado del reclamo {Code}", complaint.Code);
        }
        return Result.Success();
    }
}
