namespace Sonora.Sources.Audius;

public sealed class AudiusOptions
{
    public const string SectionName = "Sources:Audius";

    public bool Enabled { get; set; }
    public string? ApiKey { get; set; }
    public string AppName { get; set; } = "Sonora";
    public string DiscoveryUrl { get; set; } = "https://api.audius.co";
}
