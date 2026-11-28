using System.Globalization;

namespace CreigPlay.Localization;

public sealed class JsonLocalizationProvider
{
    private readonly LocaleResourceLoader _loader;
    private readonly Dictionary<string, IReadOnlyDictionary<string, string>> _cache =
        new(StringComparer.OrdinalIgnoreCase);

    private LocaleDescriptor _current = LocaleCatalog.Supported[0];

    public JsonLocalizationProvider(LocaleResourceLoader? loader = null)
    {
        _loader = loader ?? new LocaleResourceLoader();
    }

    public LocaleDescriptor CurrentLocale => _current;

    public event Action<LocaleDescriptor>? LocaleChanged;

    public void SetLocale(string localeCode)
    {
        var resolved = LocaleCatalog.FindOrDefault(localeCode);
        if (string.Equals(_current.Code, resolved.Code, StringComparison.OrdinalIgnoreCase))
            return;

        _current = resolved;
        LocaleChanged?.Invoke(_current);
    }

    public string GetString(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            return string.Empty;

        var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var descriptor = _current;

        while (visited.Add(descriptor.Code))
        {
            var table = GetTable(descriptor.Code);
            if (table.TryGetValue(key, out var value) && !string.IsNullOrEmpty(value))
                return value;

            if (string.Equals(descriptor.Code, LocaleCatalog.DefaultLocaleCode, StringComparison.OrdinalIgnoreCase))
                break;

            descriptor = LocaleCatalog.FindOrDefault(descriptor.FallbackCode);
        }

        return key;
    }

    public string Format(string key, params object?[] arguments)
    {
        var template = GetString(key);
        var culture = ResolveCulture(_current.Code);
        return string.Format(culture, template, arguments);
    }

    private IReadOnlyDictionary<string, string> GetTable(string localeCode)
    {
        if (_cache.TryGetValue(localeCode, out var existing))
            return existing;

        var loaded = _loader.LoadEmbedded(localeCode);
        _cache[localeCode] = loaded;
        return loaded;
    }

    private static CultureInfo ResolveCulture(string code)
    {
        try
        {
            return CultureInfo.GetCultureInfo(code);
        }
        catch (CultureNotFoundException)
        {
            return CultureInfo.InvariantCulture;
        }
    }
}
