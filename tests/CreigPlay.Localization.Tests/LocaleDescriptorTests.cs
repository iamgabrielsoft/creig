using CreigPlay.Localization;
using Xunit;

namespace CreigPlay.Localization.Tests;

public sealed class LocaleDescriptorTests
{
    [Fact]
    public void DefaultsFallbackToEnUsAndLeftToRight()
    {
        var descriptor = new LocaleDescriptor("de-DE", "German (Germany)", "Deutsch");
        Assert.Equal("en-US", descriptor.FallbackCode);
        Assert.False(descriptor.IsRightToLeft);
    }
}
