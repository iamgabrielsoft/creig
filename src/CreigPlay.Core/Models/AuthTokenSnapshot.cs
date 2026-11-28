namespace CreigPlay.Core.Models;

public sealed record AuthTokenSnapshot(
    string AccessToken,
    string? RefreshToken,
    DateTimeOffset ExpiresAtUtc,
    string Scope)
{
    public bool IsExpired(DateTimeOffset nowUtc, TimeSpan? skew = null) =>
        nowUtc + (skew ?? TimeSpan.FromMinutes(1)) >= ExpiresAtUtc;
}
