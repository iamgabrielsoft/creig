using CreigPlay.Core.Models;
using CreigPlay.Presentation.Mappers;
using Xunit;

namespace CreigPlay.Presentation.Tests;

public sealed class PlaybackErrorMapperTests
{
    [Fact]
    public void ToLocalizationKey_ReturnsNonEmptyKeysForErrorKinds()
    {
        foreach (var kind in Enum.GetValues<PlaybackErrorKind>())
        {
            var key = PlaybackErrorMapper.ToLocalizationKey(kind);
            Assert.False(string.IsNullOrWhiteSpace(key));
        }
    }
}
