using DeLaSur.Api.Extensions;
using DeLaSur.Api.Infrastructure;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Authorization;
using DeLaSur.Application.SlotTypes.Create;
using DeLaSur.Application.SlotTypes.Deactivate;
using DeLaSur.Application.SlotTypes.Get;
using DeLaSur.Application.SlotTypes.Update;

namespace DeLaSur.Api.Endpoints.SlotTypes;

internal sealed class SlotTypeEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup(Tags.SlotTypes).WithTags(Tags.SlotTypes)
            .RequireAuthorization(PermissionCodes.ProductsManage);
        group.MapGet("", async (IQueryHandler<GetSlotTypesQuery, IReadOnlyList<SlotTypeResponse>> handler, CancellationToken ct) =>
            (await handler.Handle(new(), ct)).Match(Results.Ok, CustomResults.Problem));
        group.MapGet("product-types", async (IQueryHandler<GetProductTypesQuery, IReadOnlyList<ProductTypeResponse>> handler, CancellationToken ct) =>
            (await handler.Handle(new(), ct)).Match(Results.Ok, CustomResults.Problem));
        group.MapPost("", async (CreateSlotTypeCommand command, ICommandHandler<CreateSlotTypeCommand, int> handler, CancellationToken ct) =>
            (await handler.Handle(command, ct)).Match(id => Results.Created($"/api/SlotTypes/{id}", new { id }), CustomResults.Problem));
        group.MapPut("{id:int}", async (int id, UpdateSlotTypeCommand command, ICommandHandler<UpdateSlotTypeCommand> handler, CancellationToken ct) =>
            id != command.Id ? Results.BadRequest() : (await handler.Handle(command, ct)).Match(Results.NoContent, CustomResults.Problem));
        group.MapDelete("{id:int}", async (int id, ICommandHandler<DeactivateSlotTypeCommand> handler, CancellationToken ct) =>
            (await handler.Handle(new(id), ct)).Match(Results.NoContent, CustomResults.Problem));
    }
}
