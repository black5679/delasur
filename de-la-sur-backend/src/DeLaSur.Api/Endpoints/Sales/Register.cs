using DeLaSur.Api.Extensions;
using DeLaSur.Api.Infrastructure;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Authorization;
using DeLaSur.Application.Sales.Register;
using DeLaSur.SharedKernel;

namespace DeLaSur.Api.Endpoints.Sales;

internal sealed class Register : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup(Tags.Sales);
        group.MapPost("", async (
            RegisterSaleCommand command,
            ICommandHandler<RegisterSaleCommand, RegisterSaleResponse> handler,
            CancellationToken cancellationToken) =>
        {
            Result<RegisterSaleResponse> result = await handler.Handle(command, cancellationToken);
            return result.Match(Results.Created, CustomResults.Problem);
        })
        .WithTags(Tags.Sales)
        .HasPermission(PermissionCodes.SalesManage);
    }
}
