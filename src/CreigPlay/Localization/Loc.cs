using System.ComponentModel;
using System.Globalization;

namespace CreigPlay.Localization;

public sealed class Loc : INotifyPropertyChanged
{
    internal const string IndexerPropertyName = "Item[]";

    private static readonly JsonLocalizationProvider Provider = new();
    private static AppLanguage _language = AppLanguage.English;

    private Loc()
    {
    }

    public static Loc Instance { get; } = new();

    public static IReadOnlyList<LocaleDescriptor> AvailableLocales => LocaleCatalog.Supported;

    public static LocaleDescriptor CurrentLocale => Provider.CurrentLocale;

    public static event Action? LanguageChanged;

    public event PropertyChangedEventHandler? PropertyChanged;

    public static AppLanguage Language
    {
        get => _language;
        set
        {
            if (_language == value)
                return;

            _language = value;
            Provider.SetLocale(ToLocaleCode(value));

            LanguageChanged?.Invoke();
            Instance.PropertyChanged?.Invoke(
                Instance,
                new PropertyChangedEventArgs(IndexerPropertyName));
        }
    }

    public static void SetLocale(string localeCode)
    {
        Provider.SetLocale(localeCode);
        _language = Provider.CurrentLocale.Code.StartsWith("zh", StringComparison.OrdinalIgnoreCase)
            ? AppLanguage.ChineseSimplified
            : AppLanguage.English;

        LanguageChanged?.Invoke();
        Instance.PropertyChanged?.Invoke(
            Instance,
            new PropertyChangedEventArgs(IndexerPropertyName));
    }

    public string this[string key] => T(key);

    public static string T(string key)
    {
        var localized = Provider.GetString(key);
        if (!string.Equals(localized, key, StringComparison.Ordinal))
            return localized;

        return Strings.Lookup(key, _language) ?? key;
    }

    public static string F(string key, params object?[] arguments) =>
        string.Format(CultureInfo.CurrentCulture, T(key), arguments);

    public static AppLanguage Resolve(LanguageChoice choice) => choice switch
    {
        LanguageChoice.English => AppLanguage.English,
        LanguageChoice.ChineseSimplified => AppLanguage.ChineseSimplified,
        _ => DetectSystemLanguage()
    };

    public static LanguageChoice ToChoice(AppLanguage? stored) => stored switch
    {
        AppLanguage.English => LanguageChoice.English,
        AppLanguage.ChineseSimplified => LanguageChoice.ChineseSimplified,
        _ => LanguageChoice.System
    };

    public static AppLanguage? ToStored(LanguageChoice choice) => choice switch
    {
        LanguageChoice.English => AppLanguage.English,
        LanguageChoice.ChineseSimplified => AppLanguage.ChineseSimplified,
        _ => null
    };

    public static AppLanguage DetectSystemLanguage() =>
        CultureInfo.CurrentUICulture.Name.StartsWith("zh", StringComparison.OrdinalIgnoreCase)
            ? AppLanguage.ChineseSimplified
            : AppLanguage.English;

    private static string ToLocaleCode(AppLanguage language) => language switch
    {
        AppLanguage.ChineseSimplified => "zh-CN",
        _ => LocaleCatalog.DefaultLocaleCode
    };
}
