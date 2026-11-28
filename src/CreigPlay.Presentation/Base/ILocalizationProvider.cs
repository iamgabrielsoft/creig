namespace CreigPlay.Presentation.Base;

public interface ILocalizationProvider
{
    event Action? LanguageChanged;
    string GetString(string key);
    string Format(string key, params object?[] args);
}
