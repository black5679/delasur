using DeLaSur.Application.Abstractions.Authentication;
using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Users;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Users.Login;

internal sealed class RevokeSessionCommandHandler(
    IApplicationDbContext context,
    ITokenProvider tokenProvider) : ICommandHandler<RevokeSessionCommand>
{
    public async Task<Result> Handle(RevokeSessionCommand command, CancellationToken cancellationToken)
    {
        string tokenHash = tokenProvider.HashRefreshToken(command.RefreshToken);
        User? user = await context.Users.SingleOrDefaultAsync(
            candidate => candidate.RefreshTokenHash == tokenHash, cancellationToken);

        if (user is not null)
        {
            user.RevokeRefreshToken();
            await context.SaveChangesAsync(cancellationToken);
        }

        return Result.Success();
    }
}
