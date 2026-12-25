using System;
using System.Collections.Generic;
using System.Text;
using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.RawMaterials;

public class Cut : Entity
{
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public Cut() { }
    public Cut(string code, string name)
    {
        Code = code;
        Name = name;
    }
}
