using System.Globalization;

namespace CreigPlay.Lyrics.Providers;

public static class LrclibQueryBuilder
{
    public const string BaseUrl = "https://lrclib.net/api/get";

    public static string BuildUrl(string track, string artist, TimeSpan duration)
    {
        var query = $"?track_name={Uri.EscapeDataString(track)}&artist_name={Uri.EscapeDataString(artist)}";
        if (duration > TimeSpan.Zero)
            query += $"&duration={Math.Round(duration.TotalSeconds).ToString(CultureInfo.InvariantCulture)}";

        return BaseUrl + query;
    }
}
