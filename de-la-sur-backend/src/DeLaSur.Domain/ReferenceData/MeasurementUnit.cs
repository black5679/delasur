namespace DeLaSur.Domain.ReferenceData;

public sealed class MeasurementUnit : ReferenceType
{
    public string Symbol { get; private set; } = null!;
    private MeasurementUnit() { }
    public MeasurementUnit(string code, string name, string symbol, int order) : base(code, name, order) => Symbol = symbol;
    public void UpdateMeasurement(string name, string symbol, int order, bool isActive)
    {
        Update(name, order, isActive); Symbol = symbol.Trim();
    }
}
