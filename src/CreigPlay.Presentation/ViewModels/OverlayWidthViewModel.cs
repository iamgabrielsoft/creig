using CreigPlay.Core.Models;
using CreigPlay.Presentation.Base;

namespace CreigPlay.Presentation.ViewModels;

public sealed class OverlayWidthViewModel : ViewModelBase
{
    private double _width = 800;
    private readonly Action<double> _onChanged;

    public OverlayWidthViewModel(Action<double> onChanged)
    {
        _onChanged = onChanged;
    }

    public double MinWidth => OverlayDimensions.MinWidth;
    public double MaxWidth => OverlayDimensions.MaxWidth;

    public double Width
    {
        get => _width;
        set
        {
            var clamped = Math.Clamp(value, MinWidth, MaxWidth);
            if (SetProperty(ref _width, clamped))
            {
                OnPropertyChanged(nameof(PixelLabel));
                _onChanged(clamped);
            }
        }
    }

    public string PixelLabel => $"{Math.Round(_width):0} px";
}
