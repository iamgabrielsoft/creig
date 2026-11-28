using CreigPlay.Presentation.Base;
using CreigPlay.Presentation.Mappers;

namespace CreigPlay.Presentation.ViewModels;

public sealed class OpacityControlViewModel : ViewModelBase
{
    private double _opacity = 0.96;
    private readonly Action<double> _onChanged;

    public OpacityControlViewModel(Action<double> onChanged)
    {
        _onChanged = onChanged;
    }

    public double Opacity
    {
        get => _opacity;
        set
        {
            var clamped = Math.Clamp(value, 0.2, 1.0);
            if (SetProperty(ref _opacity, clamped))
            {
                OnPropertyChanged(nameof(PercentLabel));
                _onChanged(clamped);
            }
        }
    }

    public string PercentLabel => OpacityFormatter.FormatPercent(_opacity);
}
