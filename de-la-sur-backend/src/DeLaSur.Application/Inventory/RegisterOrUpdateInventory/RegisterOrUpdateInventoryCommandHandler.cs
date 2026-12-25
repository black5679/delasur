using System.Runtime.InteropServices.Marshalling;
using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Inventory;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Inventory.RegisterOrUpdate;

internal sealed class RegisterOrUpdateInventoryCommandHandler : ICommandHandler<RegisterOrUpdateInventoryCommand>
{
    private readonly IApplicationDbContext context;
    public RegisterOrUpdateInventoryCommandHandler(IApplicationDbContext context)
    {
        this.context = context;
    }
    public async Task<Result> Handle(RegisterOrUpdateInventoryCommand command, CancellationToken cancellationToken)
    {
        if (command.ItemStocks.Count != 0)
        {
            var itemStocks = new List<ItemStock>();
            var itemIds = command.ItemStocks.Select(x => x.ItemId).ToList();
            var vaultIds = command.ItemStocks.Select(x => x.VaultId).ToList();
            var lengths = command.ItemStocks.Select(x => x.Length).ToList();
            var heights = command.ItemStocks.Select(x => x.Height).ToList();
            var widths = command.ItemStocks.Select(x => x.Width).ToList();
            var carats = command.ItemStocks.Select(x => x.Carat).ToList();
            List<ItemStock> itemStocksFounded = await (from itemStock in context.ItemStocks.Where(x => itemIds.Contains(x.ItemId) && vaultIds.Contains(x.VaultId) && lengths.Contains(x.Length) && heights.Contains(x.Height) && widths.Contains(x.Width) && carats.Contains(x.Carat))
                                                         select itemStock).ToListAsync(cancellationToken);

            foreach (RegisterOrUpdateItemStockCommand itemStockRequest in command.ItemStocks)
            {
                ItemStock? itemStockFounded = itemStocksFounded.SingleOrDefault(x => x.ItemId.Equals(itemStockRequest.ItemId) && x.VaultId.Equals(itemStockRequest.VaultId) && x.Length.Equals(itemStockRequest.Length) && x.Height.Equals(itemStockRequest.Height) && x.Width.Equals(itemStockRequest.Width) && x.Carat.Equals(itemStockRequest.Carat));
                if (itemStockFounded != null)
                {
                    itemStockFounded.Update(itemStockRequest.Stock);
                }
                else
                {
                    var metalVariant = new ItemStock(itemStockRequest.ItemId, itemStockRequest.VaultId, itemStockRequest.Name, itemStockRequest.Length, itemStockRequest.Width, itemStockRequest.Height, itemStockRequest.Carat, itemStockRequest.Stock);
                    itemStocks.Add(metalVariant);
                }
            }
            if (itemStocks.Count != 0)
            {
                await context.ItemStocks.AddRangeAsync(itemStocks, cancellationToken);
            }
        }
        return Result.Success();
    }
}
