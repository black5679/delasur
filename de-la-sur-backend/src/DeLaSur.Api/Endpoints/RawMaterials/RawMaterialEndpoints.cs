using DeLaSur.Api.Extensions;
using DeLaSur.Api.Infrastructure;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Authorization;
using DeLaSur.Application.RawMaterials.Get;
using DeLaSur.Application.RawMaterials.RegisterMetal;

namespace DeLaSur.Api.Endpoints.RawMaterials;

internal sealed class RawMaterialEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup(Tags.RawMaterials).WithTags(Tags.RawMaterials);
        group.MapGet("", async (
            IQueryHandler<GetRawMaterialsQuery, IReadOnlyList<RawMaterialResponse>> handler,
            CancellationToken cancellationToken) =>
            (await handler.Handle(new(), cancellationToken)).Match(Results.Ok, CustomResults.Problem))
            .HasPermission(PermissionCodes.RawMaterialsRead);
        group.MapGet("catalogs", async (
            IQueryHandler<GetRawMaterialCatalogsQuery, RawMaterialCatalogsResponse> handler,
            CancellationToken cancellationToken) =>
            (await handler.Handle(new(), cancellationToken)).Match(Results.Ok, CustomResults.Problem))
            .HasPermission(PermissionCodes.RawMaterialsManage);
        group.MapPost("register-metal", async (
            RegisterMetalCommand command,
            ICommandHandler<RegisterMetalCommand, int> handler,
            CancellationToken cancellationToken) =>
            (await handler.Handle(command, cancellationToken)).Match(
                id => Results.Created($"/api/RawMaterials/{id}", new { id }), CustomResults.Problem))
            .HasPermission(PermissionCodes.RawMaterialsManage);
    }
}