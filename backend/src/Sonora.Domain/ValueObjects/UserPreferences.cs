namespace Sonora.Domain.ValueObjects;

public sealed class UserPreferences : IEquatable<UserPreferences>
{
    public const int DefaultWifiBitrateKbps = 320;
    public const int DefaultCellularBitrateKbps = 128;

    private UserPreferences(
        bool adFreeOnly,
        int preferredBitrateWifi,
        int preferredBitrateCellular,
        bool downloadOnWifiOnly,
        bool explicitFilter)
    {
        if (preferredBitrateWifi <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(preferredBitrateWifi));
        }

        if (preferredBitrateCellular <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(preferredBitrateCellular));
        }

        AdFreeOnly = adFreeOnly;
        PreferredBitrateWifi = preferredBitrateWifi;
        PreferredBitrateCellular = preferredBitrateCellular;
        DownloadOnWifiOnly = downloadOnWifiOnly;
        ExplicitFilter = explicitFilter;
    }

    public bool AdFreeOnly { get; private set; }
    public int PreferredBitrateWifi { get; private set; }
    public int PreferredBitrateCellular { get; private set; }
    public bool DownloadOnWifiOnly { get; private set; }
    public bool ExplicitFilter { get; private set; }

    public static UserPreferences Default() =>
        new(
            adFreeOnly: true,
            preferredBitrateWifi: DefaultWifiBitrateKbps,
            preferredBitrateCellular: DefaultCellularBitrateKbps,
            downloadOnWifiOnly: true,
            explicitFilter: false);

    public static UserPreferences Create(
        bool adFreeOnly = true,
        int preferredBitrateWifi = DefaultWifiBitrateKbps,
        int preferredBitrateCellular = DefaultCellularBitrateKbps,
        bool downloadOnWifiOnly = true,
        bool explicitFilter = false) =>
        new(adFreeOnly, preferredBitrateWifi, preferredBitrateCellular, downloadOnWifiOnly, explicitFilter);

    public bool Equals(UserPreferences? other)
    {
        if (other is null)
        {
            return false;
        }

        return AdFreeOnly == other.AdFreeOnly
               && PreferredBitrateWifi == other.PreferredBitrateWifi
               && PreferredBitrateCellular == other.PreferredBitrateCellular
               && DownloadOnWifiOnly == other.DownloadOnWifiOnly
               && ExplicitFilter == other.ExplicitFilter;
    }

    public override bool Equals(object? obj) => Equals(obj as UserPreferences);

    public override int GetHashCode() =>
        HashCode.Combine(
            AdFreeOnly,
            PreferredBitrateWifi,
            PreferredBitrateCellular,
            DownloadOnWifiOnly,
            ExplicitFilter);
}
