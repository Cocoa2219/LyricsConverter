using System.Xml.Linq;
using LyricsConverter.Model;

namespace LyricsConverter.Parsers.Ttml;

public interface ITtmlDialectParser : IDialectParser<XDocument>;