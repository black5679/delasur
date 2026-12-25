using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Users.Get;

internal sealed class GetUsersQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetUsersQuery, IEnumerable<GetUsersResponse>>
{
    public async Task<Result<IEnumerable<GetUsersResponse>>> Handle(
        GetUsersQuery query,
        CancellationToken cancellationToken) =>
        await context.Users.AsNoTracking()
            .OrderBy(user => user.FirstName).ThenBy(user => user.LastName)
            .Select(user => new GetUsersResponse(
                user.Id,
                user.FirstName,
                user.LastName,
                user.Email,
                user.Roles.OrderBy(role => role.Role).Select(role => role.Role.ToString()).ToArray(),
                user.IsActive))
            .ToListAsync(cancellationToken);
}