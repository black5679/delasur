using System.Security.Cryptography;
using System.Text;
using DeLaSur.Application.Abstractions.Authentication;
using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Email;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Users;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Users.Store;

public sealed record RegisterStoreAccountCommand(string Email, string FirstName, string LastName, string Password) : ICommand;
public sealed record ForgotStorePasswordCommand(string Email) : ICommand;
public sealed record VerifyStoreEmailCommand(string Token) : ICommand;
public sealed record ResetStorePasswordCommand(string Token, string Password) : ICommand;

internal static class StoreAccountTokens
{
    public static readonly Error EmailUnavailable = Error.Failure("Store.EmailUnavailable", "El correo transaccional no está configurado.");
    public static readonly Error InvalidToken = Error.Problem("Store.InvalidToken", "El enlace es inválido o venció.");
    public static string Create() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
    public static string Hash(string token) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    public static Task<User?> FindOwner(IApplicationDbContext context, string token, string purpose, DateTime utcNow, CancellationToken ct) =>
        context.Users.SingleOrDefaultAsync(user => user.AccountTokenHash == Hash(token) && user.AccountTokenPurpose == purpose &&
            user.AccountTokenExpiresAt > utcNow, ct);
}

internal sealed class RegisterStoreAccountCommandHandler(
    ICommandHandler<RegisterStoreCustomerCommand> register, IApplicationDbContext context,
    IStoreAccountEmailSender emailSender, IDateTimeProvider clock) : ICommandHandler<RegisterStoreAccountCommand>
{
    public async Task<Result> Handle(RegisterStoreAccountCommand command, CancellationToken cancellationToken)
    {
        if (!emailSender.IsConfigured)
        {
            return Result.Failure(StoreAccountTokens.EmailUnavailable);
        }
        Result result = await register.Handle(new(command.Email, command.FirstName, command.LastName, command.Password), cancellationToken);
        if (result.IsFailure)
        {
            return result;
        }
        string email = command.Email.Trim().ToUpperInvariant();
        User customer = await context.Users.SingleAsync(user => user.Email == email, cancellationToken);
        string token = StoreAccountTokens.Create();
        customer.SetAccountToken(StoreAccountTokens.Hash(token), "verify-email", clock.UtcNow.AddHours(24));
        await context.SaveChangesAsync(cancellationToken);
        await emailSender.SendVerificationAsync(customer.Email, customer.FirstName, token, cancellationToken);
        return Result.Success();
    }
}

internal sealed class ForgotStorePasswordCommandHandler(IApplicationDbContext context,
    IStoreAccountEmailSender emailSender, IDateTimeProvider clock) : ICommandHandler<ForgotStorePasswordCommand>
{
    public async Task<Result> Handle(ForgotStorePasswordCommand command, CancellationToken cancellationToken)
    {
        if (!emailSender.IsConfigured)
        {
            return Result.Failure(StoreAccountTokens.EmailUnavailable);
        }
        if (string.IsNullOrWhiteSpace(command.Email))
        {
            return Result.Success();
        }
        string email = command.Email.Trim().ToUpperInvariant();
        User? customer = await context.Users.SingleOrDefaultAsync(user => user.Email == email && user.IsActive &&
            user.Roles.Any(role => role.Role == UserRole.Customer), cancellationToken);
        if (customer is not null)
        {
            string token = StoreAccountTokens.Create();
            customer.SetAccountToken(StoreAccountTokens.Hash(token), "reset-password", clock.UtcNow.AddMinutes(30));
            await context.SaveChangesAsync(cancellationToken);
            await emailSender.SendPasswordResetAsync(customer.Email, customer.FirstName, token, cancellationToken);
        }
        return Result.Success();
    }
}

internal sealed class VerifyStoreEmailCommandHandler(IApplicationDbContext context, IDateTimeProvider clock)
    : ICommandHandler<VerifyStoreEmailCommand>
{
    public async Task<Result> Handle(VerifyStoreEmailCommand command, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(command.Token))
        {
            return Result.Failure(StoreAccountTokens.InvalidToken);
        }
        User? customer = await StoreAccountTokens.FindOwner(context, command.Token, "verify-email", clock.UtcNow, cancellationToken);
        if (customer is null)
        {
            return Result.Failure(StoreAccountTokens.InvalidToken);
        }
        customer.VerifyEmail();
        await context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}

internal sealed class ResetStorePasswordCommandHandler(IApplicationDbContext context,
    IPasswordHasher passwordHasher, IDateTimeProvider clock) : ICommandHandler<ResetStorePasswordCommand>
{
    public async Task<Result> Handle(ResetStorePasswordCommand command, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(command.Password) || command.Password.Length is < 8 or > 100)
        {
            return Result.Failure(Error.Problem("Store.InvalidPassword", "La contraseña debe tener entre 8 y 100 caracteres."));
        }
        if (string.IsNullOrWhiteSpace(command.Token))
        {
            return Result.Failure(StoreAccountTokens.InvalidToken);
        }
        User? customer = await StoreAccountTokens.FindOwner(context, command.Token, "reset-password", clock.UtcNow, cancellationToken);
        if (customer is null)
        {
            return Result.Failure(StoreAccountTokens.InvalidToken);
        }
        customer.ResetPassword(passwordHasher.Hash(command.Password));
        await context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
