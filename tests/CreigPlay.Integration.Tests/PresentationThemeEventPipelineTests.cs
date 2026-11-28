using CreigPlay.Core.Enums;
using CreigPlay.Presentation.Events;
using CreigPlay.Presentation.Theming;
using CreigPlay.Presentation.ViewModels;
using Xunit;

namespace CreigPlay.Integration.Tests;

public sealed class PresentationThemeEventPipelineTests
{
    [Fact]
    public void ThemeSelector_UpdatesThemeServiceAndPublishesEvent()
    {
        var bus = new InMemoryEventBus();
        var themeService = new ThemeService();
        var selector = new ThemeSelectorViewModel(themeService);

        ThemePreset? published = null;
        using var sub = bus.Subscribe<ThemeChangedEvent>(evt => published = evt.Current);

        themeService.ThemeChanged += palette => bus.Publish(new ThemeChangedEvent(ThemePreset.Dark, palette.Preset));
        selector.SelectedPreset = ThemePreset.Glass;

        Assert.Equal(ThemePreset.Glass, themeService.CurrentPreset);
        Assert.Equal(ThemePreset.Glass, published);
    }
}
