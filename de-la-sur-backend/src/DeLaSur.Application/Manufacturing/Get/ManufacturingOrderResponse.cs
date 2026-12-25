using DeLaSur.Domain.Manufacturing;

namespace DeLaSur.Application.Manufacturing.Get;

internal static class ManufacturingOrderMapper
{
    public static ManufacturingOrderResponse Map(ManufacturingOrder order) =>
        new(order.Id, order.ProductId, order.Product!.Item!.Name, order.DestinationVaultId,
            order.DestinationVault!.Name, order.Quantity, order.Status.ToString(), order.Notes,
            order.CreatedAt, order.ConfirmedAt, order.Materials.Select(material =>
                new ManufacturingMaterialResponse(material.ItemStockId, material.ItemStock!.ItemId,
                    material.Name, material.ItemStock.Vault!.Name, material.Quantity,
                    material.ItemStock.Stock)).ToList());
}
