using DeLaSur.Domain.Catalog;
using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Inventory;

public sealed class ItemStock : Entity
{
    public int ItemId { get; private set; }
    public int VaultId { get; private set; }
    public string Name { get; private set; } = null!;
    public decimal Length { get; private set; }
    public decimal Width { get; private set; }
    public decimal Height { get; private set; }
    public decimal Carat { get; private set; }
    public int Stock { get; private set; }
    public byte[] RowVersion { get; private set; } = [];
    public Item? Item { get; }
    public Vault? Vault { get; }
    public ItemStock() { }
    public ItemStock(int itemId, int vaultId, string name, decimal length, decimal width, decimal height, decimal carat, int stock)
    {
        ItemId = itemId;
        VaultId = vaultId;
        Name = name;
        Length = length;
        Width = width;
        Height = height;
        Carat = carat;
        Stock = stock;
    }
    public void Update(int stock)
    {
        Stock += stock;
    }
}
