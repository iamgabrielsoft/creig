using CreigPlay.Core.Models;

namespace CreigPlay.Storage.Core.Settings;

public static class LyricsSourceNormalizer
{
    private static readonly HashSet<string> KnownSources = new(StringComparer.OrdinalIgnoreCase)
    {
        "Lrclib",
        "NetEase",
        "Kugou",
        "Karalyr",
        "BetterLyrics"
    };

    public static List<SourcePriorityEntry> Normalize(IEnumerable<SourcePriorityEntry>? configured)
    {
        var configuredList = configured?.ToList() ?? new List<SourcePriorityEntry>();
        var allDisabled = configuredList.Count > 0 && configuredList.All(x => !x.Enabled);
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var result = new List<SourcePriorityEntry>();

        foreach (var entry in configuredList)
        {
            if (string.IsNullOrWhiteSpace(entry.SourceId) || !KnownSources.Contains(entry.SourceId))
                continue;
            if (!seen.Add(entry.SourceId))
                continue;

            result.Add(entry with { Priority = result.Count });
        }

        foreach (var fallback in SettingsDefaults.CreateDefaultSources())
        {
            if (seen.Add(fallback.SourceId))
                result.Add(new SourcePriorityEntry(fallback.SourceId, fallback.Enabled && !allDisabled, result.Count));
        }

        return result;
    }
}
