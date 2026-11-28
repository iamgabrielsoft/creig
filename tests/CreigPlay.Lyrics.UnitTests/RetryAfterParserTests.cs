using System.Net.Http.Headers;
using CreigPlay.Lyrics.Http;
using Xunit;

namespace CreigPlay.Lyrics.UnitTests;

public sealed class RetryAfterParserTests
{
    [Fact]
    public void Parse_ReadsDeltaSecondsOrFallsBack()
    {
        var now = new DateTimeOffset(2026, 6, 1, 12, 0, 0, TimeSpan.Zero);
        var delta = new RetryConditionHeaderValue(TimeSpan.FromSeconds(45));

        Assert.Equal(TimeSpan.FromSeconds(45), RetryAfterParser.Parse(delta, now, TimeSpan.FromSeconds(10)));
        Assert.Equal(TimeSpan.FromSeconds(10), RetryAfterParser.Parse(null, now, TimeSpan.FromSeconds(10)));
    }
}
