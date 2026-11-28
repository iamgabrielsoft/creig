using System.Net.Http.Headers;

namespace CreigPlay.Playback.Engine.Spotify.Api;

public static class SpotifyRequestHeaders
{
    public static void ApplyBearerToken(HttpRequestMessage request, string accessToken) =>
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
}
