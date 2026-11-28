using CreigPlay.Presentation.Rendering;
using Xunit;

namespace CreigPlay.Presentation.Tests;

public sealed class TranslationLaneCalculatorTests
{
    [Fact]
    public void Compute_HidesLaneWhenDisabledOrMissingText()
    {
        var hidden = TranslationLaneCalculator.Compute("Translated", false, 32, 0.5);
        var visible = TranslationLaneCalculator.Compute("Translated", true, 32, 0.5);

        Assert.False(hidden.IsVisible);
        Assert.True(visible.IsVisible);
        Assert.True(visible.FontSize >= TranslationLaneCalculator.MinFontSize);
    }
}
