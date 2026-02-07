namespace LyricsConverter.Model.Metadata;

public class MetadataStore(RawMetadata raw)
{
    public string? Title { get; set; }
    public string[]? Artists { get; set; }
    public string? Album { get; set; }
    public string[]? Songwriters { get; set; }

    public RawMetadata Raw { get; } = raw;
}