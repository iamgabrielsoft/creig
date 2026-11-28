using CreigPlay.Storage.Core.Serialization;
using Xunit;

namespace CreigPlay.Storage.Tests;

public sealed class InMemoryFileSystemTests
{
    [Fact]
    public void WriteMoveReadAndDelete_BehavesConsistently()
    {
        var fs = new InMemoryFileSystem();
        fs.WriteAllText("/a/one.txt", "hello");
        Assert.True(fs.FileExists("/a/one.txt"));
        Assert.Equal("hello", fs.ReadAllText("/a/one.txt"));

        fs.MoveFile("/a/one.txt", "/a/two.txt", overwrite: true);
        Assert.False(fs.FileExists("/a/one.txt"));
        Assert.True(fs.FileExists("/a/two.txt"));

        fs.DeleteFile("/a/two.txt");
        Assert.False(fs.FileExists("/a/two.txt"));
    }
}
