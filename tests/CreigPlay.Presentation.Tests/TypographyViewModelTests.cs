using CreigPlay.Presentation.ViewModels;
using Xunit;

namespace CreigPlay.Presentation.Tests;

public sealed class TypographyViewModelTests
{
    [Fact]
    public void SettingFontSizeAndFamily_NotifiesChangeCallback()
    {
        var changes = 0;
        var vm = new TypographyViewModel(() => changes++)
        {
            FontSize = 36,
            FontFamilyName = "Cascadia Mono"
        };

        Assert.Equal(36, vm.FontSize);
        Assert.Equal("Cascadia Mono", vm.FontFamilyName);
        Assert.True(changes >= 2);
    }
}
