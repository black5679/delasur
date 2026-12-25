using DeLaSur.Api.Extensions;
using DeLaSur.Api.Infrastructure;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.RawMaterials.RegisterGem;
using DeLaSur.SharedKernel;

namespace DeLaSur.Api.Endpoints.RawMaterials;

internal sealed class RegisterGem : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup(Tags.RawMaterials);
        group.MapPost("register-gem", async (
            RegisterGemCommand command,
            ICommandHandler<RegisterGemCommand, int> handler,
            CancellationToken cancellationToken) =>
        {
            Result<int> result = await handler.Handle(command, cancellationToken);

            return result.Match(id => Results.Created($"/api/RawMaterials/{id}", new { id }), CustomResults.Problem);
        })
        .WithTags(Tags.RawMaterials)
        .HasPermission(DeLaSur.Application.Authorization.PermissionCodes.RawMaterialsManage);
    }
}
