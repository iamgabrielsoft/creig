using System.Net;
using CreigPlay.Core.Abstractions;
using CreigPlay.Core.Exceptions;
using CreigPlay.Core.Time;

namespace CreigPlay.Lyrics.Http;

public sealed class HttpResponseGuard : IHttpPolicy
{
    private readonly IClock _clock;

    public HttpResponseGuard(IClock? clock = null)
    {
        _clock = clock ?? SystemClock.Instance;
    }

    public void EnsureAvailable(HttpResponseMessage response, string sourceId)
    {
        if (response.StatusCode == HttpStatusCode.TooManyRequests || (int)response.StatusCode >= 500)
        {
            var delay = RetryAfterParser.Parse(response.Headers.RetryAfter, _clock.UtcNow, TimeSpan.FromSeconds(30));
            throw new ProviderUnavailableException(sourceId, delay);
        }
    }
}
