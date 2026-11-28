using System.IO;
using System.Xml;
using System.Xml.Linq;
using CreigPlay.Lyrics.Parsers.Ttml;
using CreigPlay.Lyrics.Translations;

namespace CreigPlay.Playback;

internal static class TtmlParser
{
    private static readonly TtmlDocumentParser Parser = new();

    public static IReadOnlyList<TimedLyric> Parse(string xml)
    {
        using var reader = XmlReader.Create(new StringReader(xml), new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null,
            MaxCharactersInDocument = 2_000_000
        });
        var doc = XDocument.Load(reader, LoadOptions.PreserveWhitespace);

        if (doc.Descendants().Any(e => (string?)e.Attribute("timeContainer") == "seq"))
            throw new FormatException("Sequential TTML is not supported.");

        foreach (var paragraph in doc.Descendants().Where(e => e.Name.LocalName == "p"))
        {
            if (!TtmlClockParser.TryParse(paragraph.Attribute("begin")?.Value, out var start) ||
                !TtmlClockParser.TryParse(paragraph.Attribute("end")?.Value, out var end))
            {
                throw new FormatException("Invalid TTML timestamp.");
            }

            if (end <= start)
                throw new FormatException("Invalid TTML line interval.");
        }

        var document = Parser.Parse(xml);
        var mapped = LyricDocumentMapper.ToTimedLyrics(document);
        var result = new TimedLyric[mapped.Count];
        for (var i = 0; i < mapped.Count; i++)
        {
            var line = mapped[i];
            result[i] = line with
            {
                Translation = TranslationNormalizer.Normalize(line.Translation, line.Text)
            };
        }

        return result;
    }
}
