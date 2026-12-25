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

internal sealed class RespondComplaintCommandHandler(IApplicationDbContext context, IEmailSender emailSender,
    ILogger<RespondComplaintCommandHandler> logger) : ICommandHandler<RespondComplaintCommand>
{
    public async Task<Result> Handle(RespondComplaintCommand c, CancellationToken cancellationToken)
    {
        Complaint? complaint = await context.Complaints.SingleOrDefaultAsync(x => x.Id == c.Id, cancellationToken);
        if (complaint is null)
        {
            return Result.Failure(Error.NotFound("Complaints.NotFound", "No se encontró el reclamo."));
        }
        complaint.Respond(c.Response);
        await context.SaveChangesAsync(cancellationToken);
        try
        { await emailSender.SendAsync(complaint.Email, $"Respuesta a tu Hoja de Reclamación {complaint.Code}", $"<h2>Respuesta de De La Sur</h2><p>{WebUtility.HtmlEncode(c.Response).Replace("\n", "<br>")}</p><p>Código: <strong>{WebUtility.HtmlEncode(complaint.Code)}</strong></p>", cancellationToken); }
        catch (Exception exception) { logger.LogWarning(exception, "No se pudo enviar la respuesta del reclamo {Code}", complaint.Code); }
        return Result.Success();
    }
}
