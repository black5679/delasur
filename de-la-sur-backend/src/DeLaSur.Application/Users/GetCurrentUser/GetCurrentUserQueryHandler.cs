using DeLaSur.Application.Abstractions.Authentication;
using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Users;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Users.GetCurrent;

internal sealed class GetCurrentUserQueryHandler(IApplicationDbContext context, IUserContext userContext)
    : IQueryHandler<GetCurrentUserQuery, CurrentUserResponse>
{
    public async Task<Result<CurrentUserResponse>> Handle(
        GetCurrentUserQuery query, CancellationToken cancellationToken)
    {
        User? user = await context.Users.AsNoTracking().Include(x => x.Roles)
            .SingleOrDefaultAsync(x => x.Id == userContext.UserId && x.IsActive, cancellationToken);
        if (user is null)
        {
            return Result.Failure<CurrentUserResponse>(UserErrors.NotFound(userContext.UserId));
        }
        return new CurrentUserResponse(user.Id, user.Email, user.FirstName, user.LastName,
            user.Roles.Select(x => x.Role.ToString()).OrderBy(x => x).ToArray());
    }
}
