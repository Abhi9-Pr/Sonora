using System.Text.Json.Serialization;

namespace Sonora.Sources.Audius;

internal sealed class AudiusDiscoveryResponse
{
    public List<string>? Data { get; set; }
}

internal sealed class AudiusTrackListResponse
{
    public List<AudiusTrackDto>? Data { get; set; }
}

internal sealed class AudiusTrackResponse
{
    public AudiusTrackDto? Data { get; set; }
}

internal sealed class AudiusTrackDto
{
    public string? Id { get; set; }
    public string? Title { get; set; }
    public AudiusUserDto? User { get; set; }
    public int? Duration { get; set; }
    public AudiusArtworkDto? Artwork { get; set; }
    public string? Isrc { get; set; }
    public int? Bitrate { get; set; }
    public bool? Downloadable { get; set; }

    [JsonPropertyName("play_count")]
    public int? PlayCount { get; set; }

    [JsonPropertyName("release_date")]
    public string? ReleaseDate { get; set; }

    [JsonPropertyName("album_backlink")]
    public AudiusAlbumBacklinkDto? AlbumBacklink { get; set; }
}

internal sealed class AudiusUserDto
{
    public string? Name { get; set; }
    public string? Handle { get; set; }
}

internal sealed class AudiusArtworkDto
{
    [JsonPropertyName("150x150")]
    public string? Size150 { get; set; }

    [JsonPropertyName("480x480")]
    public string? Size480 { get; set; }

    [JsonPropertyName("1000x1000")]
    public string? Size1000 { get; set; }
}

internal sealed class AudiusAlbumBacklinkDto
{
    [JsonPropertyName("playlist_name")]
    public string? PlaylistName { get; set; }
}
