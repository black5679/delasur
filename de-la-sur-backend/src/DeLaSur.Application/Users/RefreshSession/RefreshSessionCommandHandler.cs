using DeLaSur.Application.Abstractions.Authentication;
using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Users;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Users.Login;

internal sealed class RefreshSessionCommandHandler(
    IApplicationDbContext context,
    ITokenProvider tokenProvider) : ICommandHandler<RefreshSessionCommand, AuthenticationResult>
{
    public async Task<Result<AuthenticationResult>> Handle(RefreshSessionCommand command, CancellationToken cancellationToken)
    {
        string tokenHash = tokenProvider.HashRefreshToken(command.RefreshToken);
        User? user = await context.Users.Include(user => user.Roles)
            .SingleOrDefaultAsync(user => user.RefreshTokenHash == tokenHash, cancellationToken);

        if (user is null || !user.HasValidRefreshToken(tokenHash, DateTime.UtcNow))
        {
            return Result.Failure<AuthenticationResult>(UserErrors.InvalidRefreshToken);
        }

        string refreshToken = tokenProvider.CreateRefreshToken();
        DateTime expiresAt = tokenProvider.GetRefreshTokenExpiration();
        user.SetRefreshToken(tokenProvider.HashRefreshToken(refreshToken), expiresAt);
        await context.SaveChangesAsync(cancellationToken);

        return new AuthenticationResult(tokenProvider.Create(user), refreshToken, expiresAt);
    }
}
