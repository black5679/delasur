using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.RawMaterials.GetGems;

internal sealed class GetGemsQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetGemsQuery, IReadOnlyList<GetGemsResponse>>
{
    public async Task<Result<IReadOnlyList<GetGemsResponse>>> Handle(
        GetGemsQuery query,
        CancellationToken cancellationToken)
    {
        List<GetGemsResponse> gems = await context.Gems
            .AsNoTracking()
            .Include(gem => gem.Item)
            .OrderBy(gem => gem.Item!.Name)
            .Select(gem => new GetGemsResponse(gem.Id, gem.ItemId, gem.Item!.Name))
            .ToListAsync(cancellationToken);

        return gems;
    }
}

