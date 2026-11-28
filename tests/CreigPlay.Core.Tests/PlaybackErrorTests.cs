using CreigPlay.Core.Models;
using Xunit;

namespace CreigPlay.Core.Tests;

public sealed class PlaybackErrorTests
{
    [Fact]
    public void PreservesKindAndDetail()
    {
        var error = new PlaybackError(PlaybackErrorKind.RateLimited, "Rate limited", TimeSpan.FromSeconds(45), 429);
        Assert.Equal(PlaybackErrorKind.RateLimited, error.Kind);
        Assert.Equal("Rate limited", error.Message);
        Assert.Equal(TimeSpan.FromSeconds(45), error.RetryAfter);
        Assert.Equal(429, error.StatusCode);
    }
}
