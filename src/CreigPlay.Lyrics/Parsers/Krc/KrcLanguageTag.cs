using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace CreigPlay.Lyrics.Parsers.Krc;

public static class KrcLanguageTag
{
    private static readonly Regex TagPattern = new(
        @"^\[\s*language\s*:\s*(?<payload>[^\]]+)\s*\]$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

    public static IReadOnlyList<string?> ExtractTranslations(IEnumerable<string> lines)
    {
        foreach (var line in lines)
        {
            var match = TagPattern.Match(line.Trim());
            if (!match.Success)
                continue;

            try
            {
                var json = Encoding.UTF8.GetString(Convert.FromBase64String(match.Groups["payload"].Value.Trim()));
                using var document = JsonDocument.Parse(json);
                if (!document.RootElement.TryGetProperty("content", out var content) ||
                    content.ValueKind != JsonValueKind.Array)
                {
                    return Array.Empty<string?>();
                }

                foreach (var entry in content.EnumerateArray())
                {
                    if (!entry.TryGetProperty("type", out var typeProp) || typeProp.GetInt32() != 1)
                        continue;

                    if (!entry.TryGetProperty("lyricContent", out var lyricContent) ||
                        lyricContent.ValueKind != JsonValueKind.Array)
                    {
                        continue;
                    }

                    var results = new List<string?>();
                    foreach (var row in lyricContent.EnumerateArray())
                    {
                        if (row.ValueKind != JsonValueKind.Array)
                        {
                            results.Add(null);
                            continue;
                        }

                        var joined = string.Concat(row.EnumerateArray()
                            .Where(item => item.ValueKind == JsonValueKind.String)
                            .Select(item => item.GetString()));
                        results.Add(string.IsNullOrWhiteSpace(joined) ? null : joined.Trim());
                    }

                    return results;
                }
            }
            catch (FormatException)
            {
                return Array.Empty<string?>();
            }
            catch (JsonException)
            {
                return Array.Empty<string?>();
            }
        }

        return Array.Empty<string?>();
    }
}
