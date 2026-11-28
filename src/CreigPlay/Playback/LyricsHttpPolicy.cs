using System.Net;
using System.Net.Http;
using CreigPlay.Core.Time;
using CreigPlay.Lyrics.Http;

namespace CreigPlay.Playback;

internal sealed class LyricsUnavailableException(TimeSpan retryAfter) : HttpRequestException
{
    public TimeSpan RetryAfter { get; } = retryAfter;
}

internal static class LyricsHttpPolicy
{
    private static readonly TimeSpan DefaultCooldown = TimeSpan.FromSeconds(30);

    public static void Check(HttpResponseMessage response)
    {
        if (response.StatusCode == HttpStatusCode.TooManyRequests || (int)response.StatusCode >= 500)
        {
            var delay = RetryAfterParser.Parse(
                response.Headers.RetryAfter,
                SystemClock.Instance.UtcNow,
                DefaultCooldown);
            throw new LyricsUnavailableException(delay);
        }
    }
}
