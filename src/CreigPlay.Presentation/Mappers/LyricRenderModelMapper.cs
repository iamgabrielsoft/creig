using CreigPlay.Core.Models;
using CreigPlay.Presentation.Rendering;

namespace CreigPlay.Presentation.Mappers;

public static class LyricRenderModelMapper
{
    public static LyricRenderModel Map(
        LyricLine? activeLine,
        LyricLine? nextLine,
        TimeSpan position,
        bool showNextLine,
        bool showTranslation,
        double primaryFontSize)
    {
        if (activeLine is null)
        {
            return new LyricRenderModel(
                string.Empty,
                string.Empty,
                false,
                Array.Empty<SweepSegment>(),
                new TranslationLaneState(false, string.Empty, 0, TranslationLaneCalculator.MinFontSize),
                false);
        }

        var segments = SweepLayoutBuilder.Build(activeLine, position);
        var progress = activeLine.HasWords ? SweepLayoutBuilder.AggregateProgress(segments) : 1.0;
        var translation = TranslationLaneCalculator.Compute(activeLine.Translation, showTranslation, primaryFontSize, progress);
        var secondary = translation.IsVisible
            ? string.Empty
            : (showNextLine ? nextLine?.Text ?? string.Empty : string.Empty);

        return new LyricRenderModel(
            activeLine.Text,
            secondary,
            activeLine.HasWords,
            segments,
            translation,
            activeLine.IsPlainText);
    }
}
