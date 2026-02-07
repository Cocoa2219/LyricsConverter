using System.Xml;
using System.Xml.Linq;
using LyricsConverter.Model;

namespace LyricsConverter.Parsers.Ttml;

public class TtmlParser(IList<ITtmlDialectParser> dialectParsers) : ILyricsParser
{
    /// <inheritdoc />
    public string Format => "ttml";

    /// <inheritdoc />
    public bool CanParse(Stream stream)
    {
        var originalPosition = stream.Position;
        try
        {
            using var reader = XmlReader.Create(stream, new XmlReaderSettings { IgnoreComments = true, IgnoreWhitespace = true, CloseInput = false });
            while (reader.Read())
            {
                if (reader.NodeType == XmlNodeType.Element && reader.Name.Equals("tt", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }
        finally
        {
            stream.Position = originalPosition;
        }
    }

    /// <inheritdoc />
    public Lyrics Parse(Stream stream)
    {
        var originalPosition = stream.Position;
        try
        {
            var xmlDoc = XDocument.Load(stream);

            if (xmlDoc.Root == null || !xmlDoc.Root.Name.LocalName.Equals("tt", StringComparison.OrdinalIgnoreCase))
            {
                throw new FormatException("The provided stream does not contain valid TTML content.");
            }

            var parser = dialectParsers.FirstOrDefault(p => p.CanParse(xmlDoc)) ?? throw new NotSupportedException("No suitable TTML dialect parser found.");
            return parser.Parse(xmlDoc);
        }
        finally
        {
            stream.Position = originalPosition;
        }
    }

    /// <inheritdoc />
    public Task<Lyrics> ParseAsync(Stream stream, CancellationToken cancellationToken = default)
    {
        var originalPosition = stream.Position;
        try
        {
            var xmlDoc = XDocument.Load(stream);

            if (xmlDoc.Root == null || !xmlDoc.Root.Name.LocalName.Equals("tt", StringComparison.OrdinalIgnoreCase))
            {
                throw new FormatException("The provided stream does not contain valid TTML content.");
            }

            var parser = dialectParsers.FirstOrDefault(p => p.CanParse(xmlDoc)) ?? throw new NotSupportedException("No suitable TTML dialect parser found.");
            return parser.ParseAsync(xmlDoc, cancellationToken);
        }
        finally
        {
            stream.Position = originalPosition;
        }
    }
}