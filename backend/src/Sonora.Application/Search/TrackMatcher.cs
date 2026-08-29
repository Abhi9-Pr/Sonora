using Sonora.Domain;

namespace Sonora.Application.Search;

public sealed class TrackMatcher : ITrackMatcher
{
    public const int DurationToleranceMs = 4000;

    public bool IsSameWork(SourceCandidate left, SourceCandidate right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        var leftIsrc = NormalizeIsrc(left.Isrc);
        var rightIsrc = NormalizeIsrc(right.Isrc);
        if (leftIsrc is not null && rightIsrc is not null)
        {
            return leftIsrc == rightIsrc;
        }

        return HasMatchingTitle(left, right) && HasMatchingDuration(left, right);
    }

    public double Confidence(SourceCandidate left, SourceCandidate right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        var leftIsrc = NormalizeIsrc(left.Isrc);
        var rightIsrc = NormalizeIsrc(right.Isrc);
        if (leftIsrc is not null && rightIsrc is not null && leftIsrc == rightIsrc)
        {
            return 1d;
        }

        return TokenSetRatio(TextNormalizer.Normalize(left.Title), TextNormalizer.Normalize(right.Title));
    }

    public IReadOnlyList<IReadOnlyList<SourceCandidate>> Cluster(IReadOnlyList<SourceCandidate> candidates)
    {
        ArgumentNullException.ThrowIfNull(candidates);
        if (candidates.Count == 0)
        {
            return [];
        }

        var items = candidates.ToArray();
        var parent = Enumerable.Range(0, items.Length).ToArray();

        int Find(int index)
        {
            while (parent[index] != index)
            {
                parent[index] = parent[parent[index]];
                index = parent[index];
            }

            return index;
        }

        void Union(int left, int right)
        {
            left = Find(left);
            right = Find(right);
            if (left != right)
            {
                parent[right] = left;
            }
        }

        for (var i = 0; i < items.Length; i++)
        {
            for (var j = i + 1; j < items.Length; j++)
            {
                if (IsSameWork(items[i], items[j]))
                {
                    Union(i, j);
                }
            }
        }

        return items
            .Select((candidate, index) => (candidate, root: Find(index)))
            .GroupBy(pair => pair.root, pair => pair.candidate)
            .Select(group => (IReadOnlyList<SourceCandidate>)group.ToArray())
            .ToArray();
    }

    private static bool HasMatchingTitle(SourceCandidate left, SourceCandidate right) =>
        TextNormalizer.Normalize(left.Title) == TextNormalizer.Normalize(right.Title)
        && TextNormalizer.Normalize(left.Title).Length > 0;

    private static bool HasMatchingDuration(SourceCandidate left, SourceCandidate right)
    {
        if (left.DurationMs is not int leftMs || right.DurationMs is not int rightMs)
        {
            return false;
        }

        return Math.Abs(leftMs - rightMs) <= DurationToleranceMs;
    }

    private static string? NormalizeIsrc(string? isrc)
    {
        if (string.IsNullOrWhiteSpace(isrc))
        {
            return null;
        }

        var compact = new string(isrc.Where(char.IsLetterOrDigit).ToArray());
        return compact.Length == 0 ? null : compact.ToUpperInvariant();
    }

    internal static double TokenSetRatio(string left, string right)
    {
        var leftTokens = Tokens(left);
        var rightTokens = Tokens(right);
        if (leftTokens.Count == 0 && rightTokens.Count == 0)
        {
            return 1d;
        }

        if (leftTokens.Count == 0 || rightTokens.Count == 0)
        {
            return 0d;
        }

        var intersection = leftTokens.Intersect(rightTokens, StringComparer.Ordinal).Count();
        return 2d * intersection / (leftTokens.Count + rightTokens.Count);
    }

    private static HashSet<string> Tokens(string value) =>
        value.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToHashSet(StringComparer.Ordinal);
}
