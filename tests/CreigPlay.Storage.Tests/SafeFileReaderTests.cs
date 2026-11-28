using CreigPlay.Storage.Core.Serialization;
using CreigPlay.Storage.Core.Settings;
using Xunit;

namespace CreigPlay.Storage.Tests;

public sealed class SafeFileReaderTests
{
    [Fact]
    public void ReadJson_ReturnsNullForMissingOrMalformedFile()
    {
        var fs = new InMemoryFileSystem();
        var reader = new SafeFileReader(fs);

        Assert.Null(reader.ReadJson<SettingsSnapshot>("/missing.json"));
        fs.WriteAllText("/bad.json", "{not valid json");
        Assert.Null(reader.ReadJson<SettingsSnapshot>("/bad.json"));
    }
}
