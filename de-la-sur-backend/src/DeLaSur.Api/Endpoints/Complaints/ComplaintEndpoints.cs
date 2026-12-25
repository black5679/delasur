using DeLaSur.Api.Extensions;
using DeLaSur.Api.Infrastructure;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Authorization;
using DeLaSur.Application.Complaints;

namespace DeLaSur.Api.Endpoints.Complaints;

internal sealed class ComplaintEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        RouteGroupBuilder publicGroup = app.MapGroup("Complaints").WithTags("Complaints");
        publicGroup.MapPost("", async (CreateComplaintCommand c, ICommandHandler<CreateComplaintCommand, string> h, CancellationToken ct) =>
            (await h.Handle(c, ct)).Match(code => Results.Created($"/api/Complaints/{code}", new { code }), CustomResults.Problem)).RequireRateLimiting("store-auth");
        publicGroup.MapGet("track", async (string code, string documentNumber, IQueryHandler<TrackComplaintQuery, ComplaintTrackingResponse> h, CancellationToken ct) =>
            (await h.Handle(new(code, documentNumber), ct)).Match(Results.Ok, CustomResults.Problem)).RequireRateLimiting("store-auth");
        publicGroup.MapGet("", async (int? page, int? pageSize, string? search, string? type, string? status, IQueryHandler<GetComplaintsQuery, DeLaSur.Application.Abstractions.Data.PagedResponse<ComplaintResponse>> h, CancellationToken ct) =>
            (await h.Handle(new(page ?? 1, pageSize ?? 10, search, type, status), ct)).Match(Results.Ok, CustomResults.Problem))
            .RequireAuthorization(PermissionCodes.ComplaintsManage);
        publicGroup.MapPut("{id:int}/response", async (int id, RespondComplaintRequest request, ICommandHandler<RespondComplaintCommand> h, CancellationToken ct) =>
            (await h.Handle(new(id, request.Response), ct)).Match(Results.NoContent, CustomResults.Problem))
            .RequireAuthorization(PermissionCodes.ComplaintsManage);
        publicGroup.MapPut("{id:int}/status", async (int id, ChangeStatusRequest request,
            ICommandHandler<ChangeComplaintStatusCommand> h, CancellationToken ct) =>
            (await h.Handle(new(id, request.Status), ct)).Match(Results.NoContent, CustomResults.Problem))
            .RequireAuthorization(PermissionCodes.ComplaintsManage);
    }
    private sealed record RespondComplaintRequest(string Response);
    private sealed record ChangeStatusRequest(string Status);
}
