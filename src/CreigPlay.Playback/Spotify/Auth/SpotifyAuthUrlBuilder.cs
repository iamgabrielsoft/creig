using CreigPlay.Core.Models;

namespace CreigPlay.Playback.Engine.Spotify.Auth;

public static class SpotifyAuthUrlBuilder
{
    public static string Build(
        string clientId,
        PkceChallengePair pkce,
        string state,
        string redirectUri = SpotifyEndpoints.DefaultRedirectUri,
        string? scope = null)
    {
        var query = string.Join("&", new[]
        {
            $"client_id={Uri.EscapeDataString(clientId)}",
            "response_type=code",
            $"redirect_uri={Uri.EscapeDataString(redirectUri)}",
            $"code_challenge_method={Uri.EscapeDataString(pkce.Method)}",
            $"code_challenge={Uri.EscapeDataString(pkce.CodeChallenge)}",
            $"state={Uri.EscapeDataString(state)}",
            $"scope={Uri.EscapeDataString(scope ?? SpotifyScopes.DefaultScopeString)}"
        });

        return $"{SpotifyEndpoints.AuthorizeUrl}?{query}";
    }
}
