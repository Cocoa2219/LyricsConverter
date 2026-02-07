using LyricsConverter.Model.Metadata;

namespace LyricsConverter.Model;

public class Lyrics(
    MetadataStore metadata,
    IReadOnlyList<LyricsLine> lines,
    TimeSpan? duration = null)
{
    public MetadataStore Metadata { get; } = metadata;
    public TimeSpan? Duration { get; } = duration;

    public IReadOnlyList<LyricsLine> Lines { get; } = lines;

    public string? Title => Metadata.Title;
    public string[]? Artists => Metadata.Artists;
    public string? Album => Metadata.Album;
}