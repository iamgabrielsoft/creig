using System.Net.Http.Headers;

namespace CreigPlay.Lyrics.Http;

public static class UserAgentBuilder
{
    public static ProductInfoHeaderValue CreateDefault(string productName = "CreigPlay", string version = "2.0") =>
        new(productName, version);
}
