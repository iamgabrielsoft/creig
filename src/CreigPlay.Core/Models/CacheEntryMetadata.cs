namespace CreigPlay.Core.Models;

public sealed record CacheEntryMetadata(
    string CacheKey,
    string SourceId,
    DateTimeOffset WrittenAtUtc,
    TimeSpan Lifetime,
    LyricQuality Quality)
{
    public bool IsExpired(DateTimeOffset nowUtc) => nowUtc - WrittenAtUtc > Lifetime;
}
