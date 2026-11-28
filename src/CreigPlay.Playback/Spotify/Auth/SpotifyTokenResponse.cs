using System.Text.Json.Serialization;
using CreigPlay.Core.Models;

namespace CreigPlay.Playback.Engine.Spotify.Auth;

public sealed record SpotifyTokenResponse
{
    [JsonPropertyName("access_token")]
    public string? AccessToken { get; init; }

    [JsonPropertyName("token_type")]
    public string? TokenType { get; init; }

    [JsonPropertyName("scope")]
    public string? Scope { get; init; }

    [JsonPropertyName("expires_in")]
    public int ExpiresInSeconds { get; init; }

    [JsonPropertyName("refresh_token")]
    public string? RefreshToken { get; init; }

    public AuthTokenSnapshot? ToSnapshot(DateTimeOffset issuedAtUtc, string? fallbackRefreshToken = null)
    {
        if (string.IsNullOrWhiteSpace(AccessToken))
            return null;

        var lifetime = ExpiresInSeconds > 0 ? TimeSpan.FromSeconds(ExpiresInSeconds) : TimeSpan.FromHours(1);
        return new AuthTokenSnapshot(
            AccessToken,
            string.IsNullOrWhiteSpace(RefreshToken) ? fallbackRefreshToken : RefreshToken,
            issuedAtUtc + lifetime,
            Scope ?? string.Empty);
    }
}
