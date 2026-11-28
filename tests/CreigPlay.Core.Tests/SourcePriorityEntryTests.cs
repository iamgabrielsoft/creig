using CreigPlay.Core.Models;
using Xunit;

namespace CreigPlay.Core.Tests;

public sealed class SourcePriorityEntryTests
{
    [Fact]
    public void CapturesSourcePriorityAndState()
    {
        var entry = new SourcePriorityEntry("karalyr", true, 1);
        Assert.Equal("karalyr", entry.SourceId);
        Assert.True(entry.Enabled);
        Assert.Equal(1, entry.Priority);
    }
}
