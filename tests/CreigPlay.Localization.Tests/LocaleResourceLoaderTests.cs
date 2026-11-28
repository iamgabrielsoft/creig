using System.Text;
using CreigPlay.Localization;
using Xunit;

namespace CreigPlay.Localization.Tests;

public sealed class LocaleResourceLoaderTests
{
    [Fact]
    public void Deserialize_ParsesJsonDictionaryStream()
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes("{\"App_Title\":\"CreigPlay\"}"));
        var map = LocaleResourceLoader.Deserialize(stream);

        Assert.Single(map);
        Assert.Equal("CreigPlay", map["App_Title"]);
    }
}
