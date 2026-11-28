namespace CreigPlay.Lyrics.Matching;

public static class FilenameMetadataParser
{
    public static (string Artist, string Title) SplitArtistAndTitle(string filename)
    {
        if (string.IsNullOrWhiteSpace(filename))
            return (string.Empty, string.Empty);

        var parts = filename
            .Split(" - ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (parts.Length < 2)
            return (string.Empty, filename.Trim());

        return (parts[0], parts[1]);
    }
}
