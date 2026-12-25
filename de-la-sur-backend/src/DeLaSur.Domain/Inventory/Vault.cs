using System;
using System.Collections.Generic;
using System.Text;
using DeLaSur.Domain.Catalog;
using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Inventory;

public sealed class Vault : AuditableEntity
{
    private readonly List<ItemStock> itemStocks = [];
    public int VaultTypeId { get; private set; }
    public string Name { get; private set; } = null!;
    public VaultType? VaultType { get; }
    public IReadOnlyCollection<ItemStock> ItemStocks => itemStocks.AsReadOnly();
    public Vault() { }
    public Vault(int vaultTypeId, string name)
    {
        Update(vaultTypeId, name, true);
    }
    public void Update(int vaultTypeId, string name, bool isActive)
    {
        VaultTypeId = vaultTypeId;
        Name = name.Trim();
        IsActive = isActive;
    }
    public void Deactivate() => IsActive = false;
}

