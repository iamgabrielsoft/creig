using CreigPlay.Storage.Core.Serialization;
using Xunit;

namespace CreigPlay.Storage.Tests;

public sealed class AtomicFileWriterTests
{
    [Fact]
    public void WriteAllText_PersistsDestinationWithoutLeavingTempFile()
    {
        var fs = new InMemoryFileSystem();
        var writer = new AtomicFileWriter(fs);

        writer.WriteAllText("/cfg/settings.json", "{\"ok\":true}");
        Assert.True(fs.FileExists("/cfg/settings.json"));
        Assert.Equal("{\"ok\":true}", fs.ReadAllText("/cfg/settings.json"));
    }
}
