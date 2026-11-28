using CreigPlay.Core.Models;

namespace CreigPlay.Playback;

internal static class LyricDocumentMapper
{
    public static IReadOnlyList<TimedLyric> ToTimedLyrics(LyricDocument document)
    {
        if (document.IsEmpty)
            return Array.Empty<TimedLyric>();

        return ToTimedLyrics(document.Lines);
    }

    public static IReadOnlyList<TimedLyric> ToTimedLyrics(IReadOnlyList<LyricLine> lines)
    {
        if (lines.Count == 0)
            return Array.Empty<TimedLyric>();

        var result = new TimedLyric[lines.Count];
        for (var i = 0; i < lines.Count; i++)
        {
            result[i] = ToTimedLyric(lines[i]);
        }

        return result;
    }

    public static TimedLyric ToTimedLyric(LyricLine line)
    {
        var words = line.Words.Count == 0
            ? Array.Empty<TimedWord>()
            : line.Words.Select(word => new TimedWord(word.Start, word.End, word.Text)).ToArray();

        return new TimedLyric(line.Start, line.Text)
        {
            End = line.End,
            IsPlainText = line.IsPlainText,
            IsEstimatedTiming = line.IsEstimatedTiming,
            Translation = line.Translation,
            Words = words
        };
    }

    public static IReadOnlyList<LyricLine> ToLyricLines(IReadOnlyList<TimedLyric> lyrics)
    {
        if (lyrics.Count == 0)
            return Array.Empty<LyricLine>();

        var result = new LyricLine[lyrics.Count];
        for (var i = 0; i < lyrics.Count; i++)
        {
            result[i] = ToLyricLine(lyrics[i]);
        }

        return result;
    }

    public static LyricLine ToLyricLine(TimedLyric lyric)
    {
        var words = lyric.Words.Count == 0
            ? Array.Empty<LyricWord>()
            : lyric.Words.Select(word => new LyricWord(word.Start, word.End, word.Text)).ToArray();

        return new LyricLine(lyric.At, lyric.Text)
        {
            End = lyric.End,
            IsPlainText = lyric.IsPlainText,
            IsEstimatedTiming = lyric.IsEstimatedTiming,
            Translation = lyric.Translation,
            Words = words
        };
    }

    public static LyricDocument ToDocument(IReadOnlyList<TimedLyric> lyrics, LyricFormat format = LyricFormat.Unknown) =>
        lyrics.Count == 0 ? LyricDocument.Empty : new LyricDocument(format, ToLyricLines(lyrics));

    public static TrackMetadata ToTrackMetadata(string track, string artist, TimeSpan duration) =>
        new(new TrackId($"{artist}\n{track}"), track, artist, duration);
}
