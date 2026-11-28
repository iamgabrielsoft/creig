using System.Reflection;
using System.Text.Json;

namespace CreigPlay.Localization;

public sealed class LocaleResourceLoader
{
    private readonly Assembly _assembly;

    public LocaleResourceLoader(Assembly? assembly = null)
    {
        _assembly = assembly ?? typeof(LocaleResourceLoader).Assembly;
    }

    public IReadOnlyDictionary<string, string> LoadEmbedded(string localeCode)
    {
        var resourceName = $"CreigPlay.Localization.Resources.{localeCode}.json";
        using var stream = _assembly.GetManifestResourceStream(resourceName);
        if (stream is null)
            return new Dictionary<string, string>(StringComparer.Ordinal);

        return Deserialize(stream);
    }

    public IReadOnlyDictionary<string, string> LoadFromFile(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            return new Dictionary<string, string>(StringComparer.Ordinal);

        using var stream = File.OpenRead(filePath);
        return Deserialize(stream);
    }

    public static IReadOnlyDictionary<string, string> Deserialize(Stream stream)
    {
        var parsed = JsonSerializer.Deserialize<Dictionary<string, string>>(stream);
        return parsed is null
            ? new Dictionary<string, string>(StringComparer.Ordinal)
            : new Dictionary<string, string>(parsed, StringComparer.Ordinal);
    }
}
