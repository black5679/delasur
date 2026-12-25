using DeLaSur.Api.Extensions;
using DeLaSur.Api.Infrastructure;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Users.GetCurrent;

namespace DeLaSur.Api.Endpoints.Users;

internal sealed class GetCurrent : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet($"{Tags.Users}/me", async (
            IQueryHandler<GetCurrentUserQuery, CurrentUserResponse> handler,
            CancellationToken cancellationToken) =>
            (await handler.Handle(new(), cancellationToken)).Match(Results.Ok, CustomResults.Problem))
            .RequireAuthorization()
            .WithTags(Tags.Users);
    }
}
