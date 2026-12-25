using DeLaSur.Application.Abstractions.Authentication;
using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Users;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Users.Login;

internal sealed class LoginUserCommandHandler(
    IApplicationDbContext context,
    IPasswordHasher passwordHasher,
    ITokenProvider tokenProvider) : ICommandHandler<LoginUserCommand, AuthenticationResult>
{
    public async Task<Result<AuthenticationResult>> Handle(LoginUserCommand command, CancellationToken cancellationToken)
    {
        User? user = await context.Users
            .Include(u => u.Roles)
            .SingleOrDefaultAsync(u => u.Email == command.Email, cancellationToken);

        if (user is null || !user.IsActive)
        {
            return Result.Failure<AuthenticationResult>(UserErrors.NotFoundByEmail);
        }

        bool verified = passwordHasher.Verify(command.Password, user.PasswordHash);

        if (!verified)
        {
            return Result.Failure<AuthenticationResult>(UserErrors.NotFoundByEmail);
        }

        string accessToken = tokenProvider.Create(user);
        string refreshToken = tokenProvider.CreateRefreshToken();
        DateTime expiresAt = tokenProvider.GetRefreshTokenExpiration();
        user.SetRefreshToken(tokenProvider.HashRefreshToken(refreshToken), expiresAt);
        await context.SaveChangesAsync(cancellationToken);

        return new AuthenticationResult(accessToken, refreshToken, expiresAt);
    }
}
