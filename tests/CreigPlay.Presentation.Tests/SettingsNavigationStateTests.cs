using CreigPlay.Presentation.Navigation;
using Xunit;

namespace CreigPlay.Presentation.Tests;

public sealed class SettingsNavigationStateTests
{
    [Fact]
    public void ActiveSection_RaisesPropertyChangedOnUpdate()
    {
        var nav = new SettingsNavigationState();
        var changed = false;
        nav.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(SettingsNavigationState.ActiveSection))
                changed = true;
        };

        nav.ActiveSection = SettingsSection.Appearance;
        Assert.True(changed);
        Assert.NotEmpty(nav.Sections);
    }
}
