using DeLaSur.Api.Extensions;
using DeLaSur.Api.Infrastructure;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Users.Get;
using DeLaSur.SharedKernel;
using Microsoft.AspNetCore.Mvc;

namespace DeLaSur.Api.Endpoints.Users;

internal sealed class Get : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup(Tags.Users);
        group.MapGet("", async (
            IQueryHandler<GetUsersQuery, IEnumerable<GetUsersResponse>> handler,
            CancellationToken cancellationToken) =>
        {
            var query = new GetUsersQuery();
            Result<IEnumerable<GetUsersResponse>> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Users)
        .HasPermission(DeLaSur.Application.Authorization.PermissionCodes.UsersManage);
    }
}
