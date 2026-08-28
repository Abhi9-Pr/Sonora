namespace Sonora.Sources.Audius;

public interface IAudiusNodeSelector
{
    Uri Select(IReadOnlyList<Uri> nodes, Uri? exclude);
}
