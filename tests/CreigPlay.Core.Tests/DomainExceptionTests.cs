using CreigPlay.Core.Exceptions;
using CreigPlay.Core.Models;
using Xunit;

namespace CreigPlay.Core.Tests;

public sealed class DomainExceptionTests
{
    [Fact]
    public void SpecializedExceptions_PreserveMetadata()
    {
        var authEx = new AuthorizationRequiredException("Spotify_NeedsAuth");
        var parseEx = new LyricParseException(LyricFormat.Ttml, "Invalid XML");
        var providerEx = new ProviderUnavailableException("lrclib", TimeSpan.FromSeconds(30));
        var storageEx = new StorageCorruptionException("/tmp/settings.json", "Corrupt");

        Assert.Equal("Spotify_NeedsAuth", authEx.LocalizationKey);
        Assert.Equal(LyricFormat.Ttml, parseEx.Format);
        Assert.Equal("lrclib", providerEx.SourceId);
        Assert.Equal(TimeSpan.FromSeconds(30), providerEx.RetryAfter);
        Assert.Equal("/tmp/settings.json", storageEx.FilePath);
    }
}
