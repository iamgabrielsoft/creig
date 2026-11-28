using CreigPlay.Core.Models;
using CreigPlay.Presentation.Mappers;
using Xunit;

namespace CreigPlay.Presentation.Tests;

public sealed class LyricRenderModelMapperTests
{
    [Fact]
    public void Map_ProducesPrimaryTranslationOrNextLineFields()
    {
        var active = new LyricLine(TimeSpan.FromSeconds(1), "First line") { Translation = "Primera linea" };
        var next = new LyricLine(TimeSpan.FromSeconds(5), "Second line");

        var bilingual = LyricRenderModelMapper.Map(active, next, TimeSpan.FromSeconds(2), showNextLine: true, showTranslation: true, primaryFontSize: 32);
        Assert.Equal("First line", bilingual.PrimaryText);
        Assert.True(bilingual.Translation.IsVisible);
        Assert.Equal("Primera linea", bilingual.Translation.Text);

        var nextLine = LyricRenderModelMapper.Map(active, next, TimeSpan.FromSeconds(2), showNextLine: true, showTranslation: false, primaryFontSize: 32);
        Assert.Equal("Second line", nextLine.SecondaryText);
    }
}
