using System.Net;
using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Email;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Complaints;
using DeLaSur.SharedKernel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DeLaSur.Application.Complaints;

internal sealed class GetComplaintsQueryHandler(IApplicationDbContext context) : IQueryHandler<GetComplaintsQuery, PagedResponse<ComplaintResponse>>
{
    public async Task<Result<PagedResponse<ComplaintResponse>>> Handle(GetComplaintsQuery q, CancellationToken cancellationToken)
    {
        int page = Pagination.Page(q.Page); int pageSize = Pagination.PageSize(q.PageSize);
        IQueryable<Complaint> source = context.Complaints.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(q.Search)) { string term = q.Search.Trim(); source = source.Where(x => x.Code!.Contains(term) || x.ConsumerName.Contains(term) || x.DocumentNumber.Contains(term) || x.Email.Contains(term)); }
        if (!string.IsNullOrWhiteSpace(q.Status))
        {
            source = source.Where(x => x.Status == q.Status);
        }
        if (Enum.TryParse(q.Type, true, out ComplaintType type))
        {
            source = source.Where(x => x.Type == type);
        }
        int total = await source.CountAsync(cancellationToken);
        List<ComplaintResponse> items = await source.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize).Select(x => new ComplaintResponse(
            x.Id, x.Code!, x.CreatedAt, x.ConsumerName, x.DocumentType, x.DocumentNumber, x.Address, x.Phone,
            x.Email, x.IsMinor, x.RepresentativeName, x.RepresentativeAddress, x.RepresentativePhone,
            x.RepresentativeEmail, x.GoodType == ComplaintGoodType.Product ? "Product" : "Service", x.GoodDescription,
            x.ClaimedAmount, x.Type == ComplaintType.Claim ? "Claim" : "Complaint", x.Detail,
            x.Request, x.Status, x.ProviderResponse, x.RespondedAt)).ToListAsync(cancellationToken);
        return new PagedResponse<ComplaintResponse>(items, page, pageSize, total);
    }
}
