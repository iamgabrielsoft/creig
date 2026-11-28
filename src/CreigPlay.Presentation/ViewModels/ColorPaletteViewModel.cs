using System.Windows.Input;
using CreigPlay.Core.Models;
using CreigPlay.Presentation.Base;
using CreigPlay.Presentation.Commands;
using CreigPlay.Storage.Core.Presets;

namespace CreigPlay.Presentation.ViewModels;

public sealed class ColorPaletteViewModel : ViewModelBase
{
    private string _selectedHex = "#FFFFFFFF";
    private readonly Action<string> _onSelected;

    public ColorPaletteViewModel(Action<string> onSelected)
    {
        _onSelected = onSelected;
        SelectColorCommand = new RelayCommand<string>(hex =>
        {
            if (ColorRgba.TryParseHex(hex, out var parsed))
                SelectedHex = parsed.ToHex();
        });
    }

    public IReadOnlyList<ColorPreset> Presets => ColorPresetCatalog.DefaultPresets;
    public ICommand SelectColorCommand { get; }

    public string SelectedHex
    {
        get => _selectedHex;
        set
        {
            if (ColorRgba.TryParseHex(value, out var parsed) && SetProperty(ref _selectedHex, parsed.ToHex()))
                _onSelected(_selectedHex);
        }
    }
}
