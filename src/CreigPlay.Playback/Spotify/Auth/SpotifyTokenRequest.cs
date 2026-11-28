namespace CreigPlay.Playback.Engine.Spotify.Auth;

public sealed record SpotifyTokenRequest(
    string GrantType,
    string ClientId,
    string? Code = null,
    string? RedirectUri = null,
    string? CodeVerifier = null,
    string? RefreshToken = null)
{
    public Dictionary<string, string> ToFormFields()
    {
        var fields = new Dictionary<string, string>
        {
            ["grant_type"] = GrantType,
            ["client_id"] = ClientId
        };

        if (!string.IsNullOrEmpty(Code))
            fields["code"] = Code;
        if (!string.IsNullOrEmpty(RedirectUri))
            fields["redirect_uri"] = RedirectUri;
        if (!string.IsNullOrEmpty(CodeVerifier))
            fields["code_verifier"] = CodeVerifier;
        if (!string.IsNullOrEmpty(RefreshToken))
            fields["refresh_token"] = RefreshToken;

        return fields;
    }
}
