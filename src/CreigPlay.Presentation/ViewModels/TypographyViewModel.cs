using CreigPlay.Presentation.Base;
using CreigPlay.Storage.Core.Presets;

namespace CreigPlay.Presentation.ViewModels;

public sealed class TypographyViewModel : ViewModelBase
{
    private double _fontSize = 46;
    private string _fontFamilyName = "Segoe UI Variable Display";
    private readonly Action _onChanged;

    public TypographyViewModel(Action onChanged)
    {
        _onChanged = onChanged;
    }

    public IReadOnlyList<FontPreset> Presets => FontPresetCatalog.DefaultPresets;

    public double FontSize
    {
        get => _fontSize;
        set
        {
            var clamped = Math.Clamp(value, 18, 96);
            if (SetProperty(ref _fontSize, clamped))
                _onChanged();
        }
    }

    public string FontFamilyName
    {
        get => _fontFamilyName;
        set
        {
            if (!string.IsNullOrWhiteSpace(value) && SetProperty(ref _fontFamilyName, value))
                _onChanged();
        }
    }
}
