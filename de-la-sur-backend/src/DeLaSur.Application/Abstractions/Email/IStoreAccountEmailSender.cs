namespace DeLaSur.Application.Abstractions.Email;

public interface IStoreAccountEmailSender
{
    bool IsConfigured { get; }
    Task SendVerificationAsync(string email, string firstName, string token, CancellationToken cancellationToken);
    Task SendPasswordResetAsync(string email, string firstName, string token, CancellationToken cancellationToken);
}
