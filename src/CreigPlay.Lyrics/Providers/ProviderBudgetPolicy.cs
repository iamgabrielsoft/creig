namespace CreigPlay.Lyrics.Providers;

public sealed class ProviderBudgetPolicy
{
    public TimeSpan DefaultTimeout { get; init; } = TimeSpan.FromSeconds(3);
    public TimeSpan NetEaseTimeout { get; init; } = TimeSpan.FromSeconds(5);
    public TimeSpan KugouTimeout { get; init; } = TimeSpan.FromSeconds(6);
    public TimeSpan MissCacheLifetime { get; init; } = TimeSpan.FromMinutes(5);
    public TimeSpan ErrorCacheLifetime { get; init; } = TimeSpan.FromMinutes(1);

    public TimeSpan GetTimeout(string sourceId) => sourceId switch
    {
        "NetEase" => NetEaseTimeout,
        "Kugou" => KugouTimeout,
        _ => DefaultTimeout
    };
}
