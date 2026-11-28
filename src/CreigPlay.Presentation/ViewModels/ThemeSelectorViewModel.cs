using CreigPlay.Core.Enums;
using CreigPlay.Presentation.Base;
using CreigPlay.Presentation.Theming;

namespace CreigPlay.Presentation.ViewModels;

public sealed class ThemeSelectorViewModel : ViewModelBase
{
    private readonly ThemeService _themeService;
    private ThemePreset _selectedPreset;

    public ThemeSelectorViewModel(ThemeService themeService)
    {
        _themeService = themeService;
        _selectedPreset = themeService.CurrentPreset;
    }

    public IReadOnlyList<ThemePalette> Palettes => ThemePaletteCatalog.All;

    public ThemePreset SelectedPreset
    {
        get => _selectedPreset;
        set
        {
            if (SetProperty(ref _selectedPreset, value))
                _themeService.Apply(value);
        }
    }
}
