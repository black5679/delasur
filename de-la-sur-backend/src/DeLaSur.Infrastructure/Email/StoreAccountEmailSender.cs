using DeLaSur.Application.Abstractions.Email;
using Microsoft.Extensions.Configuration;

namespace DeLaSur.Infrastructure.Email;

internal sealed class StoreAccountEmailSender(IEmailSender sender, IConfiguration configuration) : IStoreAccountEmailSender
{
    public bool IsConfigured => !string.IsNullOrWhiteSpace(configuration["Email:ResendApiKey"]) &&
        !string.IsNullOrWhiteSpace(configuration["Email:From"]);

    public Task SendVerificationAsync(string email, string firstName, string token, CancellationToken cancellationToken) =>
        SendAccountEmail(email, firstName, "Verifica tu correo", "Activa tu cuenta", "Verificar mi correo", "verify_email", token, cancellationToken);

    public Task SendPasswordResetAsync(string email, string firstName, string token, CancellationToken cancellationToken) =>
        SendAccountEmail(email, firstName, "Restablece tu contraseña", "Solicitud de cambio de contraseña", "Restablecer contraseña", "reset_token", token, cancellationToken);

    private Task SendAccountEmail(string recipient, string firstName,
        string subject, string heading, string action, string parameter, string token, CancellationToken cancellationToken)
    {
        string storeUrl = (configuration["Email:StoreUrl"] ?? "").TrimEnd('/');
        string link = $"{storeUrl}/?{parameter}={Uri.EscapeDataString(token)}";
        string html = $"<div style=\"font-family:Arial,sans-serif;max-width:560px;margin:auto\"><h1>{heading}</h1><p>Hola {System.Net.WebUtility.HtmlEncode(firstName)},</p><p>Usa el siguiente enlace para continuar:</p><p><a href=\"{link}\" style=\"display:inline-block;padding:12px 18px;background:#5b1f2b;color:#fff;text-decoration:none\">{action}</a></p><p>Si no solicitaste esta acción, puedes ignorar este correo.</p></div>";
        return sender.SendAsync(recipient, subject, html, cancellationToken);
    }
}
