using LyricsConverter.Model.Metadata;

namespace LyricsConverter.Parsers;

public interface IMetadataParser<in T>
{
    MetadataStore Parse(T input);
}