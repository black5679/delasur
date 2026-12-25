namespace DeLaSur.Application.Abstractions.Email;

public interface IEmailSender
{
    Task SendAsync(string recipient, string subject, string html, CancellationToken cancellationToken);
}
