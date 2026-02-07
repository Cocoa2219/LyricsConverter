using System.Xml.Linq;
using LyricsConverter.Model;
using LyricsConverter.Model.Metadata;

namespace LyricsConverter.Parsers.Ttml.Dialects;

public class AmllTtmlParser : ITtmlDialectParser
{
    /// <inheritdoc />
    public string Dialect => "amll";

    private static readonly XNamespace AmllNs = "http://www.example.com/ns/amll";
    private static readonly XNamespace TtmNs = "http://www.w3.org/ns/ttml#metadata";
    private static readonly XNamespace ItunesNs = "http://music.apple.com/lyric-ttml-internal";
    private static readonly XNamespace TtNs = "http://www.w3.org/ns/ttml";

    /// <inheritdoc />
    public bool CanParse(XDocument input)
    {
        var root = input.Root;
        if (root == null || root.Name.LocalName != "tt")
        {
            return false;
        }

        var amllNamespace = root.Attribute(XNamespace.Xmlns + "amll")?.Value;
        return amllNamespace != null && amllNamespace.Contains("http://www.example.com/ns/amll");
    }

    /// <inheritdoc />
    public Lyrics Parse(XDocument input)
    {
        var root = input.Root;
        var metadataNode = root?.Element(TtNs + "head")?.Element(TtNs + "metadata");

        string? title = null;
        List<string> artists = [];
        string? album = null;
        List<string> songwriters = [];
        var rawEntries = new List<XElement>();

        if (metadataNode != null)
        {
            var amllMetaNodes = metadataNode.Elements(AmllNs + "meta");
            foreach (var amllMetaNode in amllMetaNodes)
            {
                var key = amllMetaNode.Attribute("key")?.Value;
                var value = amllMetaNode.Attribute("value")?.Value;

                if (key != null && value != null)
                {
                    switch (key.ToLowerInvariant())
                    {
                        case "musicname":
                            title = value;
                            break;
                        case "artist":
                            artists.Add(value);
                            break;
                        case "album":
                            album = value;
                            break;
                    }
                }
            }

            var songwritersNode = metadataNode.Element(ItunesNs + "iTunesMetadata")?.Element(ItunesNs + "songwriters");
            if (songwritersNode != null)
            {
                songwriters.AddRange(
                    songwritersNode.Elements(ItunesNs + "songwriter")
                        .Select(sw => sw.Value)
                        .Where(name => !string.IsNullOrEmpty(name))
                );
            }

            rawEntries.AddRange(metadataNode.Elements());
        }

        var rawMetadata = new RawMetadata()
        {
            XmlElements = rawEntries
        };

        var metadata = new MetadataStore(rawMetadata)
        {
            Title = title,
            Artists = artists.Count > 0 ? artists.ToArray() : null,
            Album = album,
            Songwriters = songwriters.Count > 0 ? songwriters.ToArray() : null
        };

        var bodyNode = root?.Element(TtNs + "body");

        if (bodyNode == null)
        {
            throw new FormatException("TTML body element is missing.");
        }

        TimeSpan? duration = TimeSpan.TryParseExact(
            bodyNode.Attribute("dur")?.Value,
            @"mm\:ss\.fff",
            null,
            out var parsedDuration) ? parsedDuration : null;

        var lines = new List<LyricsLine>();

        foreach (var pNode in bodyNode.Elements(TtNs + "div").Elements(TtNs + "p"))
        {
            var line = ParseLineElement(pNode);
            if (line != null)
            {
                lines.Add(line);
            }
        }

        return new Lyrics(metadata, lines, duration);
    }

    private LyricsLine? ParseLineElement(XElement pNode)
    {
        var beginAttr = pNode.Attribute("begin")?.Value;
        var endAttr = pNode.Attribute("end")?.Value;

        if (!TryParseTimestamp(beginAttr, out var beginTime))
        {
            return null;
        }

        TryParseTimestamp(endAttr, out var endTime);

        var lineAttributes = ExtractAttributes(pNode, "begin", "end");

        var segments = pNode.Elements(TtNs + "span").Select(spanNode => ParseSegmentElement(spanNode)).OfType<LyricsSegment>().ToList();

        var text = segments.Count > 0
            ? string.Join("", segments.Select(s => s.Text))
            : pNode.Value.Trim();

        return new LyricsLine(beginTime, text, endTime, segments, lineAttributes);
    }

    private LyricsSegment? ParseSegmentElement(XElement spanNode)
    {
        var beginAttr = spanNode.Attribute("begin")?.Value;
        var endAttr = spanNode.Attribute("end")?.Value;

        if (!TryParseTimestamp(beginAttr, out var beginTime))
        {
            return null;
        }

        TryParseTimestamp(endAttr, out var endTime);

        var segmentAttributes = ExtractAttributes(spanNode, "begin", "end");

        var childSpans = spanNode.Elements(TtNs + "span").ToList();
        var children = new List<LyricsSegment>();

        if (childSpans.Count > 0)
        {
            children.AddRange(childSpans.Select(childSpan => ParseSegmentElement(childSpan)).OfType<LyricsSegment>());
        }

        var text = children.Count > 0
            ? string.Join("", children.Select(c => c.Text))
            : GetDirectTextContent(spanNode);

        return new LyricsSegment(text, beginTime, endTime, children, segmentAttributes);
    }

    private static Dictionary<string, string> ExtractAttributes(XElement element, params string[] excludeLocalNames)
    {
        var excludeSet = new HashSet<string>(excludeLocalNames, StringComparer.OrdinalIgnoreCase);
        var attributes = new Dictionary<string, string>();

        foreach (var attr in element.Attributes())
        {
            if (excludeSet.Contains(attr.Name.LocalName))
            {
                continue;
            }

            var key = attr.Name.Namespace != XNamespace.None
                ? $"{GetPrefix(element, attr.Name.Namespace)}:{attr.Name.LocalName}"
                : attr.Name.LocalName;

            attributes[key] = attr.Value;
        }

        return attributes;
    }

    private static string GetPrefix(XElement element, XNamespace ns)
    {
        var prefix = element.GetPrefixOfNamespace(ns);
        return prefix ?? ns.NamespaceName;
    }

    private static string GetDirectTextContent(XElement element)
    {
        return string.Join("", element.Nodes()
            .OfType<XText>()
            .Select(t => t.Value.Trim()));
    }

    private static bool TryParseTimestamp(string? value, out TimeSpan result)
    {
        result = TimeSpan.Zero;
        if (string.IsNullOrEmpty(value))
        {
            return false;
        }

        string[] formats = [@"mm\:ss\.fff", @"hh\:mm\:ss\.fff"];
        foreach (var format in formats)
        {
            if (TimeSpan.TryParseExact(value, format, null, out result))
            {
                return true;
            }
        }

        return false;
    }

    /// <inheritdoc />
    public Task<Lyrics> ParseAsync(XDocument input, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Parse(input));
    }
}