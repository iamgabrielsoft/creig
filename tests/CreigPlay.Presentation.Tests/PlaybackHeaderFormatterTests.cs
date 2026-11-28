using CreigPlay.Core.Models;
using CreigPlay.Presentation.Mappers;
using Xunit;

namespace CreigPlay.Presentation.Tests;

public sealed class PlaybackHeaderFormatterTests
{
    [Fact]
    public void Format_JoinsTitleAndArtist()
    {
        var track = new TrackMetadata(new TrackId("1"), "Midnight Drive", "Neon Horizon", TimeSpan.FromSeconds(214));
        var header = PlaybackHeaderFormatter.Format(track);

        Assert.Contains("Midnight Drive", header, StringComparison.Ordinal);
        Assert.Contains("Neon Horizon", header, StringComparison.Ordinal);
        Assert.Equal(string.Empty, PlaybackHeaderFormatter.Format(null));
    }
}
