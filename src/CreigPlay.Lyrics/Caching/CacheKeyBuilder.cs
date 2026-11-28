using System.Security.Cryptography;
using System.Text;
using CreigPlay.Core.Models;

namespace CreigPlay.Lyrics.Caching;

public static class CacheKeyBuilder
{
    public const string CurrentSchemaVersion = "v7";

    public static string Build(string sourceId, TrackMetadata track)
    {
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(track.CacheKeyText)));
        return $"{CurrentSchemaVersion}-{sourceId}-{hash}";
    }
}
