using CreigPlay.Presentation.Base;

namespace CreigPlay.Presentation.ViewModels;

public sealed class OverlayBehaviorViewModel : ViewModelBase
{
    private bool _glowEnabled = true;
    private bool _showNextLine = true;
    private bool _showTranslation = true;
    private bool _alwaysOnTop = true;
    private readonly Action _onChanged;

    public OverlayBehaviorViewModel(Action onChanged)
    {
        _onChanged = onChanged;
    }

    public bool GlowEnabled
    {
        get => _glowEnabled;
        set
        {
            if (SetProperty(ref _glowEnabled, value))
                _onChanged();
        }
    }

    public bool ShowNextLine
    {
        get => _showNextLine;
        set
        {
            if (SetProperty(ref _showNextLine, value))
                _onChanged();
        }
    }

    public bool ShowTranslation
    {
        get => _showTranslation;
        set
        {
            if (SetProperty(ref _showTranslation, value))
                _onChanged();
        }
    }

    public bool AlwaysOnTop
    {
        get => _alwaysOnTop;
        set
        {
            if (SetProperty(ref _alwaysOnTop, value))
                _onChanged();
        }
    }
}
