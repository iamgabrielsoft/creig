namespace CreigPlay.Playback.Engine.Spotify.Auth;

public static class SpotifyCallbackParser
{
    public static SpotifyCallbackResult Parse(Uri callbackUri, string expectedState)
    {
        var query = ParseQuery(callbackUri.Query);
        query.TryGetValue("code", out var code);
        query.TryGetValue("state", out var state);
        query.TryGetValue("error", out var error);

        var stateMatches = string.Equals(state, expectedState, StringComparison.Ordinal);
        var succeeded = stateMatches && string.IsNullOrEmpty(error) && !string.IsNullOrWhiteSpace(code);
        return new SpotifyCallbackResult(succeeded, code, state, error, stateMatches);
    }

    private static Dictionary<string, string> ParseQuery(string query)
    {
        var result = new Dictionary<string, string>(StringComparer.Ordinal);
        if (string.IsNullOrEmpty(query))
            return result;

        var trimmed = query.StartsWith('?') ? query[1..] : query;
        foreach (var segment in trimmed.Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var idx = segment.IndexOf('=');
            if (idx < 0)
            {
                result[Uri.UnescapeDataString(segment)] = string.Empty;
            }
            else
            {
                var key = Uri.UnescapeDataString(segment[..idx]);
                var value = Uri.UnescapeDataString(segment[(idx + 1)..]);
                result[key] = value;
            }
        }

        return result;
    }
}
