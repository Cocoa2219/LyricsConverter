using System.Xml;
using System.Xml.Linq;

namespace LyricsConverter.Model.Metadata;

public class RawMetadata
{
    public IReadOnlyList<XElement> XmlElements { get; init; } = [];
    public IReadOnlyList<RawMetadataEntry> RawEntries { get; init; } = [];

    public bool TryGetEntry(string key, out RawMetadataEntry? entry)
    {
        entry = RawEntries.FirstOrDefault(e => e.Key.Equals(key, StringComparison.OrdinalIgnoreCase));
        return entry != null;
    }

    public bool TryGetXmlElement(string name, out XElement? element)
    {
        element = XmlElements.FirstOrDefault(e => e.Name.LocalName.Equals(name, StringComparison.OrdinalIgnoreCase));
        return element != null;
    }
}