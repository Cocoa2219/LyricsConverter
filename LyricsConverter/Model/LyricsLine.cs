namespace LyricsConverter.Model;

public class LyricsLine(
    TimeSpan timestamp,
    string text,
    TimeSpan? endTimestamp = null,
    IReadOnlyList<LyricsSegment>? segments = null,
    IReadOnlyDictionary<string, string>? attributes = null)
{
    public TimeSpan Timestamp { get; } = timestamp;
    public TimeSpan? EndTimestamp { get; } = endTimestamp;

    public string Text { get; } = text;

    public IReadOnlyList<LyricsSegment> Segments { get; } = segments ?? [];

    public IReadOnlyDictionary<string, string> Attributes { get; } = attributes ?? new Dictionary<string, string>();
}