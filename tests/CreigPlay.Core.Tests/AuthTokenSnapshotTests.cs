using CreigPlay.Core.Models;
using Xunit;

namespace CreigPlay.Core.Tests;

public sealed class AuthTokenSnapshotTests
{
    [Fact]
    public void IsExpired_AccountsForSkewWindow()
    {
        var now = new DateTimeOffset(2026, 6, 1, 12, 0, 0, TimeSpan.Zero);
        var token = new AuthTokenSnapshot("access", "refresh", now.AddSeconds(30), "user-read-currently-playing");

        Assert.True(token.IsExpired(now, TimeSpan.FromMinutes(1)));
        Assert.False(token.IsExpired(now, TimeSpan.FromSeconds(10)));
    }
}
