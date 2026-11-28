using System.Net;
using System.Net.Http.Headers;
using CreigPlay.Core.Exceptions;
using CreigPlay.Lyrics.Http;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class HttpResponseGuardTests
{
    [Fact]
    public void EnsureAvailable_ThrowsProviderUnavailableOn429()
    {
        var guard = new HttpResponseGuard();
        using var response = new HttpResponseMessage((HttpStatusCode)429);
        response.Headers.RetryAfter = new RetryConditionHeaderValue(TimeSpan.FromSeconds(15));

        var ex = Assert.Throws<ProviderUnavailableException>(() => guard.EnsureAvailable(response, "lrclib"));
        Assert.Equal("lrclib", ex.SourceId);
        Assert.Equal(TimeSpan.FromSeconds(15), ex.RetryAfter);
    }
}
