namespace DeLaSur.Infrastructure.ElectronicInvoicing;

public sealed class NubefactOptions
{
    public const string SectionName = "Nubefact";

    public bool UseSandbox { get; init; }
    public string Route { get; init; } = string.Empty;
    public string Token { get; init; } = string.Empty;
    public string IssuerRuc { get; init; } = string.Empty;
    public string IssuerBusinessName { get; init; } = string.Empty;
}
