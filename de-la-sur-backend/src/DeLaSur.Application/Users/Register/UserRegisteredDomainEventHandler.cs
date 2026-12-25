using System.Net;
using DeLaSur.Application.Abstractions.Email;
using DeLaSur.Domain.Users;
using DeLaSur.SharedKernel;
using Microsoft.Extensions.Logging;

namespace DeLaSur.Application.Users.Register;

internal sealed class UserRegisteredDomainEventHandler(IEmailSender emailSender,
    ILogger<UserRegisteredDomainEventHandler> logger) : IDomainEventHandler<UserRegisteredDomainEvent>
{
    public async Task Handle(UserRegisteredDomainEvent domainEvent, CancellationToken cancellationToken)
    {
        string name = WebUtility.HtmlEncode(domainEvent.FirstName);
        string html = $"<div style=\"font-family:Arial,sans-serif;max-width:560px;margin:auto\"><h1>Bienvenido a De La Sur</h1><p>Hola {name},</p><p>Tu cuenta de backoffice fue creada correctamente.</p><p>Ya puedes ingresar con el correo registrado y la contraseña proporcionada por el administrador.</p></div>";
        try
        {
            await emailSender.SendAsync(domainEvent.Email, "Tu cuenta de De La Sur", html, cancellationToken);
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "No se pudo enviar el correo de bienvenida a {Email}", domainEvent.Email);
        }
    }
}
