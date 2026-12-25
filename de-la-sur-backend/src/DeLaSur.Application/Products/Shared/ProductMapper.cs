using DeLaSur.Domain.Products;

namespace DeLaSur.Application.Products;

internal static class ProductMapper
{
    public static ProductResponse Map(Product product, int availableQuantity) =>
        new(product.Id, product.ItemId, product.ProductTypeId, product.ProductType!.Name,
            product.Item!.Name, product.Sku, product.Collection, product.Subtype,
            product.GemConfiguration, product.Item.Description,
            product.IsActive, availableQuantity, product.Materials
                .Select(material => new ProductMaterialResponse(
                    material.ItemId, material.Item!.Name, material.Quantity,
                    material.SlotTypeId, material.SlotType!.Name, material.SlotName,
                    material.EstimatedWeight, material.WeightUnit, material.WastePercentage,
                    material.IsRequired, material.Position, material.Shape,
                    material.Length, material.Width))
                .ToList(), product.Images.OrderByDescending(x => x.IsPrimary).ThenBy(x => x.SortOrder)
                .Select(x => new ProductImageResponse(x.Id, x.FileName, x.IsPrimary, x.SortOrder,
                    $"/api/ProductImages/{x.Id}"))
                .ToList());
}
