using System.Xml;
using System.Xml.Linq;
using CreigPlay.Core.Abstractions;
using CreigPlay.Core.Models;

namespace CreigPlay.Lyrics.Parsers.Ttml;

public sealed class TtmlDocumentParser : ILyricParser
{
    public LyricFormat Format => LyricFormat.Ttml;

    public bool CanParse(string content) =>
        !string.IsNullOrWhiteSpace(content) && content.TrimStart().StartsWith("<", StringComparison.Ordinal);

    public LyricDocument Parse(string content, bool stripCredits = false, TimeSpan? duration = null)
    {
        if (string.IsNullOrWhiteSpace(content))
            return LyricDocument.Empty;

        var settings = new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null
        };

        using var stringReader = new StringReader(content);
        using var xmlReader = XmlReader.Create(stringReader, settings);
        var document = XDocument.Load(xmlReader, LoadOptions.PreserveWhitespace);

        var lines = new List<LyricLine>();
        foreach (var paragraph in document.Descendants().Where(e => e.Name.LocalName == "p"))
        {
            if (!TtmlClockParser.TryParse(paragraph.Attribute("begin")?.Value, out var begin))
                continue;

            var hasEnd = TtmlClockParser.TryParse(paragraph.Attribute("end")?.Value, out var end);
            var translation = TtmlTranslationExtractor.Extract(paragraph);
            var words = new List<LyricWord>();
            var textParts = new List<string>();
            var hasUntimed = false;

            CollectNodes(paragraph, words, textParts, ref hasUntimed);

            var text = string.Concat(textParts).Trim();
            if (string.IsNullOrWhiteSpace(text))
                continue;

            if (hasUntimed || (hasEnd && words.Any(w => w.End > end || w.Start < begin || w.End < w.Start)))
                words.Clear();

            lines.Add(new LyricLine(begin, text)
            {
                End = hasEnd ? end : null,
                Translation = translation,
                Words = words
            });
        }

        return new LyricDocument(LyricFormat.Ttml, lines.OrderBy(l => l.Start).ToArray());
    }

    private static void CollectNodes(
        XElement element,
        List<LyricWord> words,
        List<string> textParts,
        ref bool hasUntimed)
    {
        foreach (var node in element.Nodes())
        {
            if (node is XText textNode)
            {
                var value = textNode.Value;
                if (string.IsNullOrWhiteSpace(value))
                {
                    if (words.Count > 0 && value.Length > 0)
                        words[^1] = words[^1] with { Text = words[^1].Text + " " };
                    if (textParts.Count > 0 && value.Length > 0)
                        textParts.Add(" ");
                }
                else
                {
                    hasUntimed = true;
                    textParts.Add(value);
                }

                continue;
            }

            if (node is not XElement child || child.Name.LocalName != "span")
                continue;

            if (TtmlRoleFilter.IsBackground(child) || TtmlRoleFilter.IsTranslation(child))
                continue;

            var hasBegin = TtmlClockParser.TryParse(child.Attribute("begin")?.Value, out var begin);
            var hasEnd = TtmlClockParser.TryParse(child.Attribute("end")?.Value, out var end);

            if (hasBegin && hasEnd && !child.Elements().Any(e => e.Name.LocalName == "span"))
            {
                var spanText = child.Value;
                if (spanText.Length > 0)
                {
                    words.Add(new LyricWord(begin, end, spanText));
                    textParts.Add(spanText);
                }
            }
            else
            {
                CollectNodes(child, words, textParts, ref hasUntimed);
            }
        }
    }
}
