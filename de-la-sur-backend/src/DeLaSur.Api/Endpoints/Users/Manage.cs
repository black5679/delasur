using DeLaSur.Api.Extensions;
using DeLaSur.Api.Infrastructure;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Authorization;
using DeLaSur.Application.Users.Manage;
using DeLaSur.SharedKernel;

namespace DeLaSur.Api.Endpoints.Users;

internal sealed class Manage : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup(Tags.Users).WithTags(Tags.Users);
        group.MapPost("", async (CreateUserCommand command, ICommandHandler<CreateUserCommand, int> handler, CancellationToken ct) =>
            (await handler.Handle(command, ct)).Match(id => Results.Created($"/api/Users/{id}", new { id }), CustomResults.Problem))
            .HasPermission(PermissionCodes.UsersManage);
        group.MapPut("{id:int}", async (int id, UpdateUserCommand command, ICommandHandler<UpdateUserCommand> handler, CancellationToken ct) =>
            id != command.Id ? Results.BadRequest() : (await handler.Handle(command, ct)).Match(Results.NoContent, CustomResults.Problem))
            .HasPermission(PermissionCodes.UsersManage);
    }
}