using DeLaSur.Api.Extensions;
using DeLaSur.Api.Infrastructure;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Authorization;
using DeLaSur.Application.Vaults;
using DeLaSur.SharedKernel;

namespace DeLaSur.Api.Endpoints.Vaults;

internal sealed class VaultEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup(Tags.Vaults).WithTags(Tags.Vaults).RequireAuthorization(PermissionCodes.VaultsManage);
        group.MapGet("", async (IQueryHandler<GetVaultsQuery, IReadOnlyList<VaultResponse>> handler, CancellationToken cancellationToken) =>
            (await handler.Handle(new(), cancellationToken)).Match(Results.Ok, CustomResults.Problem));
        group.MapGet("types", async (IQueryHandler<GetVaultTypesQuery, IReadOnlyList<VaultTypeResponse>> handler, CancellationToken cancellationToken) =>
            (await handler.Handle(new(), cancellationToken)).Match(Results.Ok, CustomResults.Problem));
        group.MapGet("{id:int}", async (int id, IQueryHandler<GetVaultByIdQuery, VaultResponse> handler, CancellationToken cancellationToken) =>
            (await handler.Handle(new(id), cancellationToken)).Match(Results.Ok, CustomResults.Problem));
        group.MapPost("", async (CreateVaultCommand command, ICommandHandler<CreateVaultCommand, int> handler, CancellationToken cancellationToken) =>
            (await handler.Handle(command, cancellationToken)).Match(id => Results.Created($"/api/Vaults/{id}", new { id }), CustomResults.Problem));
        group.MapPut("{id:int}", async (int id, UpdateVaultCommand command, ICommandHandler<UpdateVaultCommand> handler, CancellationToken cancellationToken) =>
            id != command.Id ? Results.BadRequest() : (await handler.Handle(command, cancellationToken)).Match(Results.NoContent, CustomResults.Problem));
        group.MapDelete("{id:int}", async (int id, ICommandHandler<DeactivateVaultCommand> handler, CancellationToken cancellationToken) =>
            (await handler.Handle(new(id), cancellationToken)).Match(Results.NoContent, CustomResults.Problem));
    }
}
