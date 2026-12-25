using System;
using System.Collections.Generic;
using System.Text;
using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.RawMaterials;

public class Color : Entity
{
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string ColorHex { get; private set; } = null!;
    public Color() { }
    public Color(string code, string name, string colorHex)
    {
        Code = code;
        Name = name;
        ColorHex = colorHex;
    }
}
