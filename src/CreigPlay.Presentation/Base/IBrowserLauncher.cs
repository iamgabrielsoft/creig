namespace CreigPlay.Presentation.Base;

public interface IBrowserLauncher
{
    bool TryOpenUrl(string url, out string? errorMessage);
}
