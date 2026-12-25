using DeLaSur.Api.Extensions;
using DeLaSur.Api.Infrastructure;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.RawMaterials.GetGems;
using DeLaSur.SharedKernel;

namespace DeLaSur.Api.Endpoints.RawMaterials;

internal sealed class GetGems : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup(Tags.RawMaterials);
        group.MapGet("gems", async (
            IQueryHandler<GetGemsQuery, IReadOnlyList<GetGemsResponse>> handler,
            CancellationToken cancellationToken) =>
        {
            Result<IReadOnlyList<GetGemsResponse>> result = await handler.Handle(
                new GetGemsQuery(),
                cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.RawMaterials)
        .HasPermission(DeLaSur.Application.Authorization.PermissionCodes.RawMaterialsRead);
    }
}
