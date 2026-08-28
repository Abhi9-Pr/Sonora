using System.Text.Json;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Sonora.Domain.ValueObjects;

namespace Sonora.Infrastructure.Persistence;

internal sealed class UserPreferencesJsonConverter : ValueConverter<UserPreferences, string>
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    public UserPreferencesJsonConverter()
        : base(
            value => JsonSerializer.Serialize(Snapshot.From(value), Options),
            json => Snapshot.ToDomain(JsonSerializer.Deserialize<Snapshot>(json, Options)!))
    {
    }

    private sealed class Snapshot
    {
        public bool AdFreeOnly { get; set; }
        public int PreferredBitrateWifi { get; set; }
        public int PreferredBitrateCellular { get; set; }
        public bool DownloadOnWifiOnly { get; set; }
        public bool ExplicitFilter { get; set; }

        public static Snapshot From(UserPreferences preferences) =>
            new()
            {
                AdFreeOnly = preferences.AdFreeOnly,
                PreferredBitrateWifi = preferences.PreferredBitrateWifi,
                PreferredBitrateCellular = preferences.PreferredBitrateCellular,
                DownloadOnWifiOnly = preferences.DownloadOnWifiOnly,
                ExplicitFilter = preferences.ExplicitFilter
            };

        public static UserPreferences ToDomain(Snapshot snapshot) =>
            UserPreferences.Create(
                snapshot.AdFreeOnly,
                snapshot.PreferredBitrateWifi,
                snapshot.PreferredBitrateCellular,
                snapshot.DownloadOnWifiOnly,
                snapshot.ExplicitFilter);
    }
}
