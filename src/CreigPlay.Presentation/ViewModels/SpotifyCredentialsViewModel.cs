using System.Windows.Input;
using CreigPlay.Presentation.Base;
using CreigPlay.Presentation.Commands;

namespace CreigPlay.Presentation.ViewModels;

public sealed class SpotifyCredentialsViewModel : ViewModelBase
{
    private string _clientId = string.Empty;
    private string _statusMessage = string.Empty;

    public SpotifyCredentialsViewModel(Action<string> onAuthorize, Action onOpenGuide)
    {
        AuthorizeCommand = new RelayCommand(() => onAuthorize(_clientId.Trim()), () => HasValidLength);
        OpenGuideCommand = new RelayCommand(onOpenGuide);
    }

    public RelayCommand AuthorizeCommand { get; }
    public ICommand OpenGuideCommand { get; }

    public string ClientId
    {
        get => _clientId;
        set
        {
            if (SetProperty(ref _clientId, value?.Trim() ?? string.Empty))
            {
                OnPropertyChanged(nameof(HasValidLength));
                AuthorizeCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public bool HasValidLength => _clientId.Length == 32;

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }
}
