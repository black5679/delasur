using DeLaSur.Api.Extensions;
using DeLaSur.Api.Infrastructure;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Authorization;
using DeLaSur.Application.Suppliers;
using DeLaSur.SharedKernel;

namespace DeLaSur.Api.Endpoints.Suppliers;

internal sealed class SupplierEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup(Tags.Suppliers).WithTags(Tags.Suppliers).RequireAuthorization(PermissionCodes.SuppliersManage);
        group.MapGet("", async (IQueryHandler<GetSuppliersQuery, IEnumerable<SupplierResponse>> h, CancellationToken ct) => (await h.Handle(new(), ct)).Match(Results.Ok, CustomResults.Problem));
        group.MapGet("{id:int}", async (int id, IQueryHandler<GetSupplierByIdQuery, SupplierResponse> h, CancellationToken ct) => (await h.Handle(new(id), ct)).Match(Results.Ok, CustomResults.Problem));
        group.MapPost("", async (CreateSupplierCommand c, ICommandHandler<CreateSupplierCommand, int> h, CancellationToken ct) => (await h.Handle(c, ct)).Match(id => Results.Created($"/api/Suppliers/{id}", new { id }), CustomResults.Problem));
        group.MapPut("{id:int}", async (int id, UpdateSupplierCommand c, ICommandHandler<UpdateSupplierCommand> h, CancellationToken ct) => id != c.Id ? Results.BadRequest() : (await h.Handle(c, ct)).Match(Results.NoContent, CustomResults.Problem));
        group.MapDelete("{id:int}", async (int id, ICommandHandler<DeactivateSupplierCommand> h, CancellationToken ct) => (await h.Handle(new(id), ct)).Match(Results.NoContent, CustomResults.Problem));
    }
}
