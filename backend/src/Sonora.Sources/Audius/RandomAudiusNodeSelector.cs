namespace Sonora.Sources.Audius;

public sealed class RandomAudiusNodeSelector : IAudiusNodeSelector
{
    public Uri Select(IReadOnlyList<Uri> nodes, Uri? exclude)
    {
        if (nodes.Count == 0)
        {
            throw new InvalidOperationException("No Audius discovery nodes were provided.");
        }

        var pool = exclude is null
            ? nodes
            : nodes.Where(node => !UriEquals(node, exclude)).ToArray();

        if (pool.Count == 0)
        {
            pool = nodes;
        }

        return pool[Random.Shared.Next(pool.Count)];
    }

    private static bool UriEquals(Uri left, Uri right) =>
        Uri.Compare(left, right, UriComponents.SchemeAndServer, UriFormat.Unescaped, StringComparison.OrdinalIgnoreCase) == 0;
}
