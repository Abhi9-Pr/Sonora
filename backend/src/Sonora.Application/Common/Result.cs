namespace Sonora.Application.Common;

public abstract record Result<T>
{
    private Result()
    {
    }

    public sealed record Ok(T Value) : Result<T>;

    public sealed record NoAdFreeSource(IReadOnlyList<string> AvailableWithAds) : Result<T>;

    public sealed record Unavailable : Result<T>;
}
