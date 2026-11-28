using CreigPlay.Core.Time;
using Xunit;

namespace CreigPlay.Core.Tests;

public sealed class SystemClockTests
{
    [Fact]
    public void Instance_ProvidesNonNegativeElapsedTime()
    {
        var start = SystemClock.Instance.GetTimestamp();
        var elapsed = SystemClock.Instance.GetElapsedTime(start);

        Assert.True(elapsed >= TimeSpan.Zero);
        Assert.True(SystemClock.Instance.UtcNow.Year >= 2024);
    }
}
