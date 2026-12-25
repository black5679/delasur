using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Pricing;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Pricing.Set;

internal sealed class SetItemStockPriceCommandHandler(IApplicationDbContext context)
    : ICommandHandler<SetItemStockPriceCommand, SetItemStockPriceResponse>
{
    public async Task<Result<SetItemStockPriceResponse>> Handle(
        SetItemStockPriceCommand command,
        CancellationToken cancellationToken)
    {
        bool stockExists = await context.ItemStocks
            .AnyAsync(stock => stock.Id == command.ItemStockId, cancellationToken);

        if (!stockExists)
        {
            return Result.Failure<SetItemStockPriceResponse>(PricingErrors.StockNotFound(command.ItemStockId));
        }

        ItemStockPrice? price = await context.ItemStockPrices
            .SingleOrDefaultAsync(price => price.ItemStockId == command.ItemStockId, cancellationToken);

        if (price is null)
        {
            price = new ItemStockPrice(command.ItemStockId, command.Amount, command.Currency);
            await context.ItemStockPrices.AddAsync(price, cancellationToken);
        }
        else
        {
            price.Update(command.Amount, command.Currency);
        }

        await context.SaveChangesAsync(cancellationToken);
        return new SetItemStockPriceResponse(price.Id, price.ItemStockId, price.Amount, price.Currency);
    }
}
