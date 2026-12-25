using DeLaSur.Api.Extensions;
using DeLaSur.Api.Infrastructure;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Authorization;
using DeLaSur.Application.ReferenceData;

namespace DeLaSur.Api.Endpoints.ReferenceData;

internal sealed class Manage : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("MasterData")
            .WithTags("MasterData")
            .RequireAuthorization(PermissionCodes.MasterDataManage);

        group.MapGet("{catalog}", async (string catalog,
            IQueryHandler<GetMasterDataQuery, IReadOnlyList<MasterDataItemResponse>> handler,
            CancellationToken cancellationToken) =>
            (await handler.Handle(new GetMasterDataQuery(catalog), cancellationToken))
                .Match(Results.Ok, CustomResults.Problem));

        group.MapPost("{catalog}", async (string catalog, SaveMasterDataRequest request,
            ICommandHandler<SaveMasterDataCommand, int> handler, CancellationToken cancellationToken) =>
            (await handler.Handle(request.ToCommand(catalog, null), cancellationToken))
                .Match(id => Results.Created($"/api/MasterData/{catalog}/{id}", new { id }), CustomResults.Problem));

        group.MapPut("{catalog}/{id:int}", async (string catalog, int id, SaveMasterDataRequest request,
            ICommandHandler<SaveMasterDataCommand, int> handler, CancellationToken cancellationToken) =>
            (await handler.Handle(request.ToCommand(catalog, id), cancellationToken))
                .Match(_ => Results.NoContent(), CustomResults.Problem));
    }

    private sealed record SaveMasterDataRequest(string Code, string Name, int SortOrder, bool IsActive,
        int? ParentId, string? Symbol, bool? IsFinal)
    {
        public SaveMasterDataCommand ToCommand(string catalog, int? id) =>
            new(catalog, id, Code, Name, SortOrder, IsActive, ParentId, Symbol, IsFinal);
    }
}
