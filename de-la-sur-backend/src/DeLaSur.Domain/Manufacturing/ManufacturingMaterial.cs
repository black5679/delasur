using DeLaSur.Domain.Inventory;
using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Manufacturing;

public sealed class ManufacturingMaterial : Entity
{
    public int ManufacturingOrderId { get; private set; }
    public int ItemStockId { get; private set; }
    public int Quantity { get; private set; }
    public string Name { get; private set; } = null!;
    public ManufacturingOrder? ManufacturingOrder { get; }
    public ItemStock? ItemStock { get; }
    private ManufacturingMaterial() { }
    public ManufacturingMaterial(int manufacturingOrderId, int itemStockId, int quantity, string name)
    { ManufacturingOrderId = manufacturingOrderId; ItemStockId = itemStockId; Quantity = quantity; Name = name; }
}
