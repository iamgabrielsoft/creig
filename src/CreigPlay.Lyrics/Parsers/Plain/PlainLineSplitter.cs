namespace CreigPlay.Lyrics.Parsers.Plain;

public static class PlainLineSplitter
{
    public static string[] SplitNonEmpty(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return Array.Empty<string>();

        return text
            .Split(["\r\n", "\n", "\r"], StringSplitOptions.None)
            .Select(line => line.Trim())
            .Where(line => line.Length > 0)
            .ToArray();
    }
}
