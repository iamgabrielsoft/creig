namespace CreigPlay.Lyrics.Matching;

public static class ArtistNormalizer
{
    private static readonly string[] Separators = [" feat. ", " ft. ", " featuring ", " & ", ", ", " / ", "/"];

    public static string NormalizePrimary(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        var lowered = value.Trim();
        foreach (var separator in Separators)
        {
            var index = lowered.IndexOf(separator, StringComparison.OrdinalIgnoreCase);
            if (index > 0)
                lowered = lowered[..index];
        }

        return TitleNormalizer.Normalize(lowered);
    }
}
