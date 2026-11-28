using System.Windows.Input;
using CreigPlay.Presentation.Base;
using CreigPlay.Presentation.Commands;

namespace CreigPlay.Presentation.ViewModels;

public sealed class PlacementSelectorViewModel : ViewModelBase
{
    private string _selectedPlacement = "Custom";
    private readonly Action<string> _onChanged;

    public PlacementSelectorViewModel(Action<string> onChanged)
    {
        _onChanged = onChanged;
        SelectPlacementCommand = new RelayCommand<string>(name =>
        {
            if (!string.IsNullOrWhiteSpace(name))
                SelectedPlacement = name;
        });
    }

    public IReadOnlyList<string> Placements { get; } =
    [
        "Custom",
        "Top",
        "Center",
        "Bottom",
        "TopLeft",
        "TopRight",
        "BottomLeft",
        "BottomRight"
    ];

    public ICommand SelectPlacementCommand { get; }

    public string SelectedPlacement
    {
        get => _selectedPlacement;
        set
        {
            if (SetProperty(ref _selectedPlacement, value))
                _onChanged(value);
        }
    }
}
