using CreigPlay.Core.Models;
using Xunit;

namespace CreigPlay.Core.Tests;

public sealed class TrackIdTests
{
    [Fact]
    public void Empty_WhenWhitespace()
    {
        var id = new TrackId("   ");
        Assert.True(id.IsEmpty);
    }

    [Fact]
    public void ToString_ReturnsRawValue()
    {
        var id = new TrackId("track-42");
        Assert.False(id.IsEmpty);
        Assert.Equal("track-42", id.ToString());
    }
}
