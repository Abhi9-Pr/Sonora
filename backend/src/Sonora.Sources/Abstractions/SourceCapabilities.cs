namespace Sonora.Sources.Abstractions;

[Flags]
public enum SourceCapabilities
{
    None = 0,
    Search = 1,
    Stream = 2,
    Metadata = 4,
    UserLibrary = 8
}
