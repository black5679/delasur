using DeLaSur.Api.Extensions;
using DeLaSur.Api.Infrastructure;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Purchasing.Register;
using DeLaSur.SharedKernel;

namespace DeLaSur.Api.Endpoints.Purchasing;

internal sealed class Register : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup(Tags.Purchasing);
        group.MapPost("", async (
            RegisterPurchaseCommand command,
            ICommandHandler<RegisterPurchaseCommand> handler,
            CancellationToken cancellationToken) =>
        {
            Result result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.NoContent, CustomResults.Problem);
        })
        .WithTags(Tags.Purchasing)
        .HasPermission(DeLaSur.Application.Authorization.PermissionCodes.PurchasingManage);
    }
}
