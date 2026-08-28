namespace Sonora.Domain.Entities;

public sealed class Artist
{
    private Artist(
        Guid id,
        string name,
        string nameNorm,
        string? mbArtistId,
        string? imageUrl)
    {
        Id = id;
        Name = name;
        NameNorm = nameNorm;
        MbArtistId = mbArtistId;
        ImageUrl = imageUrl;
    }

    public Guid Id { get; private set; }
    public string? MbArtistId { get; private set; }
    public string Name { get; private set; }
    public string NameNorm { get; private set; }
    public string? ImageUrl { get; private set; }

    public static Artist Create(string name, string? mbArtistId = null, string? imageUrl = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        var trimmed = name.Trim();
        return new Artist(
            Guid.NewGuid(),
            trimmed,
            TextNormalizer.Normalize(trimmed),
            NormalizeOptional(mbArtistId),
            NormalizeOptional(imageUrl));
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
