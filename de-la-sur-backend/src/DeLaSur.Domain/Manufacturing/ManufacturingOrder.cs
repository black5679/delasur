using DeLaSur.Domain.Inventory;
using DeLaSur.Domain.Products;
using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Manufacturing;

public sealed class ManufacturingOrder : AuditableEntity
{
    private readonly List<ManufacturingMaterial> materials = [];
    public int ProductId { get; private set; }
    public int DestinationVaultId { get; private set; }
    public int Quantity { get; private set; }
    public int StatusId { get; private set; } = 1;
    public ManufacturingStatus Status => StatusId switch
    {
        1 => ManufacturingStatus.Pending,
        2 => ManufacturingStatus.Confirmed,
        3 => ManufacturingStatus.Cancelled,
        _ => throw new InvalidOperationException("Unknown manufacturing status.")
    };
    public ManufacturingStatusDefinition? StatusDefinition { get; }
    public string? Notes { get; private set; }
    public DateTime? ConfirmedAt { get; private set; }
    public Product? Product { get; }
    public Vault? DestinationVault { get; }
    public IReadOnlyCollection<ManufacturingMaterial> Materials => materials.AsReadOnly();
    private ManufacturingOrder() { }
    public ManufacturingOrder(int productId, int destinationVaultId, int quantity, string? notes)
    {
        Update(productId, destinationVaultId, quantity, notes);
        StatusId = 1;
    }
    public void Update(int productId, int destinationVaultId, int quantity, string? notes)
    {
        ProductId = productId;
        DestinationVaultId = destinationVaultId;
        Quantity = quantity;
        Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
    }
    public void ReplaceMaterials(IEnumerable<(int ItemStockId, int Quantity, string Name)> values)
    {
        materials.Clear();
        foreach ((int itemStockId, int quantity, string name) in values)
        {
            materials.Add(new ManufacturingMaterial(Id, itemStockId, quantity, name));
        }
    }
    public void Confirm(DateTime confirmedAt) { StatusId = 2; ConfirmedAt = confirmedAt; }
    public void Cancel() => StatusId = 3;
}
