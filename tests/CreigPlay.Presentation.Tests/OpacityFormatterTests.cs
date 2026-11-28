using CreigPlay.Presentation.Mappers;
using Xunit;

namespace CreigPlay.Presentation.Tests;

public sealed class OpacityFormatterTests
{
    [Fact]
    public void FormatPercent_ClampsAndFormatsPercentage()
    {
        Assert.Equal("90%", OpacityFormatter.FormatPercent(0.9));
        Assert.Equal("100%", OpacityFormatter.FormatPercent(1.5));
        Assert.Equal("0%", OpacityFormatter.FormatPercent(-0.2));
    }
}
