using System;
using System.Collections.Generic;
using System.Text;
using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.RawMaterials;

public class Clarity : Entity
{
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public Clarity() { }
    public Clarity(string code, string name)
    {
        Code = code;
        Name = name;
    }
}
