using System.Security.Cryptography;
using System.Text;
using CreigPlay.Core.Models;

namespace CreigPlay.Playback.Engine.Spotify.Auth;

public static class PkceGenerator
{
    public static PkceChallengePair Create()
    {
        var verifierBytes = RandomNumberGenerator.GetBytes(64);
        var verifier = Base64UrlEncode(verifierBytes);
        var challengeBytes = SHA256.HashData(Encoding.ASCII.GetBytes(verifier));
        var challenge = Base64UrlEncode(challengeBytes);
        return new PkceChallengePair(verifier, challenge);
    }

    public static string CreateStateToken(int byteCount = 24) =>
        Base64UrlEncode(RandomNumberGenerator.GetBytes(byteCount));

    public static string Base64UrlEncode(byte[] bytes) =>
        Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}
