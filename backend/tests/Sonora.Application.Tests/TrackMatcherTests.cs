using Sonora.Application.Search;
using Xunit;

namespace Sonora.Application.Tests;

public sealed class TrackMatcherTests
{
    private readonly TrackMatcher _matcher = new();

    [Fact]
    public void Same_ISRC_matches_even_when_titles_differ()
    {
        var left = Candidate("audius", "1", "Night Ride", 210_000, "USRC17607839");
        var right = Candidate("other", "2", "Completely Different Title", 99_000, "usrc-17607839");

        Assert.True(_matcher.IsSameWork(left, right));
        Assert.Equal(1d, _matcher.Confidence(left, right));
    }

    [Fact]
    public void Different_ISRCs_do_not_match()
    {
        var left = Candidate("audius", "1", "Night Ride", 210_000, "USRC17607839");
        var right = Candidate("other", "2", "Night Ride", 210_000, "USRC00000000");

        Assert.False(_matcher.IsSameWork(left, right));
    }

    [Fact]
    public void Normalised_title_and_duration_within_tolerance_match()
    {
        var left = Candidate("audius", "1", "Night Ride (Remastered 2011)", 210_000, isrc: null);
        var right = Candidate("jamendo", "2", "night ride", 213_500, isrc: null);

        Assert.True(_matcher.IsSameWork(left, right));
        Assert.Equal(1d, _matcher.Confidence(left, right), 3);
    }

    [Fact]
    public void Title_match_outside_duration_window_does_not_match()
    {
        var left = Candidate("audius", "1", "Night Ride", 210_000, isrc: null);
        var right = Candidate("jamendo", "2", "Night Ride", 215_000, isrc: null);

        Assert.False(_matcher.IsSameWork(left, right));
    }

    [Fact]
    public void Missing_duration_does_not_title_match()
    {
        var left = Candidate("audius", "1", "Night Ride", 210_000, isrc: null);
        var right = Candidate("jamendo", "2", "Night Ride", null, isrc: null);

        Assert.False(_matcher.IsSameWork(left, right));
    }

    [Fact]
    public void Empty_ISRC_falls_through_to_title_duration()
    {
        var left = Candidate("audius", "1", "Night Ride", 210_000, "  ");
        var right = Candidate("jamendo", "2", "Night Ride", 210_000, isrc: null);

        Assert.True(_matcher.IsSameWork(left, right));
    }

    [Fact]
    public void Token_set_ratio_is_dice_coefficient()
    {
        Assert.Equal(1d, _matcher.Confidence(Candidate("a", "1", "Night Ride", 1, null), Candidate("b", "2", "Ride Night", 1, null)));
        Assert.Equal(0d, _matcher.Confidence(Candidate("a", "1", "Night Ride", 1, null), Candidate("b", "2", "Hello", 1, null)));
        Assert.Equal(2d / 3d, _matcher.Confidence(Candidate("a", "1", "Night Ride", 1, null), Candidate("b", "2", "Night", 1, null)), 6);
        Assert.Equal(1d, _matcher.Confidence(Candidate("a", "1", "   ", 1, null), Candidate("b", "2", "???", 1, null)));
    }

    [Fact]
    public void Cluster_unions_transitive_matches()
    {
        var a = Candidate("audius", "1", "Song", 100_000, "ISRC1");
        var b = Candidate("b", "2", "Other Name", 50_000, "ISRC1");
        var c = Candidate("c", "3", "Unrelated", 180_000, "ISRC9");

        var clusters = _matcher.Cluster([c, b, a]);

        Assert.Equal(2, clusters.Count);
        Assert.Contains(clusters, cluster => cluster.Count == 2 && cluster.Any(item => item.SourceTrackId == "1"));
        Assert.Contains(clusters, cluster => cluster.Count == 1 && cluster[0].SourceTrackId == "3");
    }

    [Fact]
    public void Cluster_keeps_unrelated_titles_apart()
    {
        var left = Candidate("audius", "1", "Alpha", 100_000, isrc: null);
        var right = Candidate("jamendo", "2", "Beta", 100_000, isrc: null);

        var clusters = _matcher.Cluster([left, right]);

        Assert.Equal(2, clusters.Count);
    }

    private static SourceCandidate Candidate(
        string source,
        string id,
        string title,
        int? durationMs,
        string? isrc) =>
        new(
            source,
            id,
            title,
            ["Artist"],
            durationMs,
            null,
            isrc,
            null,
            320,
            true,
            true,
            1);
}
