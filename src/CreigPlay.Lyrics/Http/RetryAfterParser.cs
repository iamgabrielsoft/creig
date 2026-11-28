using System.Net.Http.Headers;

namespace CreigPlay.Lyrics.Http;

public static class RetryAfterParser
{
    public static TimeSpan Parse(RetryConditionHeaderValue? header, DateTimeOffset nowUtc, TimeSpan fallback)
    {
        if (header is null)
            return fallback;

        var delay = header.Delta ?? (header.Date - nowUtc) ?? fallback;
        return delay > TimeSpan.Zero ? delay : TimeSpan.FromSeconds(1);
    }
}
