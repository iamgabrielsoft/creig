using CreigPlay.Presentation.Mappers;
using Xunit;

namespace CreigPlay.Presentation.Tests;

public sealed class TimeFormatterTests
{
    [Fact]
    public void FormatTrackTimeAndOffset_ProducesReadableStrings()
    {
        Assert.Equal("3:34", TimeFormatter.FormatTrackTime(TimeSpan.FromSeconds(214)));
        Assert.Contains("+0.5", TimeFormatter.FormatOffsetSeconds(0.5), StringComparison.Ordinal);
        Assert.Contains("-1.0", TimeFormatter.FormatOffsetSeconds(-1.0), StringComparison.Ordinal);
    }
}
