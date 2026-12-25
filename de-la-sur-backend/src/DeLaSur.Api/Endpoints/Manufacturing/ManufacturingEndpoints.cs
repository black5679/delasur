using DeLaSur.Api.Extensions;
using DeLaSur.Api.Infrastructure;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Authorization;
using DeLaSur.Application.Manufacturing.Confirm;
using DeLaSur.Application.Manufacturing.Create;
using DeLaSur.Application.Manufacturing.Cancel;
using DeLaSur.Application.Manufacturing.Get;
using DeLaSur.Application.Manufacturing.GetById;
using DeLaSur.Application.Manufacturing.GetMaterials;
using DeLaSur.Application.Manufacturing.Update;

namespace DeLaSur.Api.Endpoints.Manufacturing;

internal sealed class ManufacturingEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup(Tags.Manufacturing).WithTags(Tags.Manufacturing).RequireAuthorization(PermissionCodes.ManufacturingManage);
        group.MapGet("", async (int? page, int? pageSize, string? search, string? status, IQueryHandler<GetManufacturingOrdersQuery, DeLaSur.Application.Abstractions.Data.PagedResponse<ManufacturingOrderResponse>> h, CancellationToken ct) => (await h.Handle(new(page ?? 1, pageSize ?? 10, search, status), ct)).Match(Results.Ok, CustomResults.Problem));
        group.MapGet("materials", async (IQueryHandler<GetRawMaterialStocksQuery, IReadOnlyList<RawMaterialStockResponse>> h, CancellationToken ct) => (await h.Handle(new(), ct)).Match(Results.Ok, CustomResults.Problem));
        group.MapGet("{id:int}", async (int id, IQueryHandler<GetManufacturingOrderByIdQuery, ManufacturingOrderResponse> h, CancellationToken ct) => (await h.Handle(new(id), ct)).Match(Results.Ok, CustomResults.Problem));
        group.MapPost("", async (CreateManufacturingOrderCommand c, ICommandHandler<CreateManufacturingOrderCommand, int> h, CancellationToken ct) => (await h.Handle(c, ct)).Match(id => Results.Created($"/api/Manufacturing/{id}", new { id }), CustomResults.Problem));
        group.MapPut("{id:int}", async (int id, UpdateManufacturingOrderCommand c, ICommandHandler<UpdateManufacturingOrderCommand> h, CancellationToken ct) => id != c.Id ? Results.BadRequest() : (await h.Handle(c, ct)).Match(Results.NoContent, CustomResults.Problem));
        group.MapPost("{id:int}/confirm", async (int id, ICommandHandler<ConfirmManufacturingOrderCommand> h, CancellationToken ct) => (await h.Handle(new(id), ct)).Match(Results.NoContent, CustomResults.Problem));
        group.MapDelete("{id:int}", async (int id, ICommandHandler<CancelManufacturingOrderCommand> h, CancellationToken ct) => (await h.Handle(new(id), ct)).Match(Results.NoContent, CustomResults.Problem));
    }
}
