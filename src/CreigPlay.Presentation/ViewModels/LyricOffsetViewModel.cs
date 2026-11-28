using System.Windows.Input;
using CreigPlay.Core.Models;
using CreigPlay.Presentation.Base;
using CreigPlay.Presentation.Commands;
using CreigPlay.Presentation.Mappers;

namespace CreigPlay.Presentation.ViewModels;

public sealed class LyricOffsetViewModel : ViewModelBase
{
    private double _offsetSeconds;
    private readonly Action<double> _onChanged;

    public LyricOffsetViewModel(Action<double> onChanged)
    {
        _onChanged = onChanged;
        ResetCommand = new RelayCommand(() => OffsetSeconds = 0.0, () => Math.Abs(_offsetSeconds) > 0.001);
        NudgeEarlierCommand = new RelayCommand(() => OffsetSeconds -= 0.2);
        NudgeLaterCommand = new RelayCommand(() => OffsetSeconds += 0.2);
    }

    public RelayCommand ResetCommand { get; }
    public ICommand NudgeEarlierCommand { get; }
    public ICommand NudgeLaterCommand { get; }

    public double OffsetSeconds
    {
        get => _offsetSeconds;
        set
        {
            var clamped = Math.Round(Math.Clamp(value, LyricOffsetEntry.MinOffsetSeconds, LyricOffsetEntry.MaxOffsetSeconds), 2);
            if (SetProperty(ref _offsetSeconds, clamped))
            {
                OnPropertyChanged(nameof(FormattedOffset));
                ResetCommand.RaiseCanExecuteChanged();
                _onChanged(clamped);
            }
        }
    }

    public string FormattedOffset => TimeFormatter.FormatOffsetSeconds(_offsetSeconds);
}
