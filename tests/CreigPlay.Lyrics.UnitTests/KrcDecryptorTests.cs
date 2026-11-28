using CreigPlay.Lyrics.Parsers.Krc;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class KrcDecryptorTests
{
    [Fact]
    public void TryDecryptBase64_RejectsInvalidPayload()
    {
        Assert.False(KrcDecryptor.TryDecryptBase64("not-valid-base64!!!", out _));
        Assert.False(KrcDecryptor.TryDecrypt(ReadOnlySpan<byte>.Empty, out _));
    }
}
