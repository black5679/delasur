using System;
using System.Collections.Generic;
using System.Text;
using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Inventory;

public sealed class VaultType : Entity
{
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public VaultType() { }
    public VaultType(string code, string name)
    {
        Code = code;
        Name = name;
    }
}
