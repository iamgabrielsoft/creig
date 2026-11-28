using CreigPlay.Lyrics.Http;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class UserAgentBuilderTests
{
    [Fact]
    public void CreateDefault_SetsProductNameAndVersion()
    {
        var ua = UserAgentBuilder.CreateDefault("CreigPlay", "1.0.0");
        Assert.Equal("CreigPlay", ua.Product?.Name);
        Assert.Equal("1.0.0", ua.Product?.Version);
    }
}
