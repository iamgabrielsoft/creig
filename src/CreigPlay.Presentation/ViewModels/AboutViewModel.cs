using CreigPlay.Presentation.Base;

namespace CreigPlay.Presentation.ViewModels;

public sealed class AboutViewModel : ViewModelBase
{
    public AboutViewModel(string version, string runtimeDescription)
    {
        Version = version;
        RuntimeDescription = runtimeDescription;
    }

    public string ProductName => "CreigPlay";
    public string Version { get; }
    public string RuntimeDescription { get; }
    public string LicenseName => "MIT License";
}
