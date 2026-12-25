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

internal sealed class CreateComplaintCommandHandler(IApplicationDbContext context, IEmailSender emailSender,
    ILogger<CreateComplaintCommandHandler> logger) : ICommandHandler<CreateComplaintCommand, string>
{
    public async Task<Result<string>> Handle(CreateComplaintCommand c, CancellationToken cancellationToken)
    {
        var complaint = new Complaint(c.ConsumerName, c.DocumentType, c.DocumentNumber, c.Address, c.Phone,
            c.Email, c.IsMinor, c.RepresentativeName, c.RepresentativeAddress, c.RepresentativePhone,
            c.RepresentativeEmail, c.GoodType, c.GoodDescription, c.ClaimedAmount, c.Type, c.Detail, c.Request);
        context.Complaints.Add(complaint);
        await context.SaveChangesAsync(cancellationToken);
        complaint.AssignCode();
        await context.SaveChangesAsync(cancellationToken);
        try
        {
            string provider = "De La Sur";
            string code = WebUtility.HtmlEncode(complaint.Code!);
            await emailSender.SendAsync(complaint.Email, $"Constancia de Hoja de Reclamación {complaint.Code}",
                $"<h2>Libro de Reclamaciones - {provider}</h2><p>Registramos tu {(complaint.Type == ComplaintType.Claim ? "reclamo" : "queja")} con el código <strong>{code}</strong>.</p><p>Fecha y hora: {complaint.CreatedAt:dd/MM/yyyy HH:mm} UTC. Conserva este código y tu documento para consultar el estado.</p><p>Responderemos por escrito dentro del plazo máximo de 15 días hábiles.</p>", cancellationToken);
        }
        catch (Exception exception) { logger.LogWarning(exception, "No se pudo enviar la constancia del reclamo {Code}", complaint.Code); }
        return complaint.Code!;
    }
}
