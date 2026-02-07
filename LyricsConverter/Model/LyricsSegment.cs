namespace LyricsConverter.Model;

public class LyricsSegment(
    string text,
    TimeSpan startTimestamp,
    TimeSpan? endTimestamp = null,
    IReadOnlyList<LyricsSegment>? children = null,
    IReadOnlyDictionary<string, string>? attributes = null)
{
    public string Text { get; } = text;
    public TimeSpan StartTimestamp { get; } = startTimestamp;
    public TimeSpan? EndTimestamp { get; } = endTimestamp;
    public IReadOnlyList<LyricsSegment> Children { get; } = children ?? [];
    public IReadOnlyDictionary<string, string> Attributes { get; } = attributes ?? new Dictionary<string, string>();
}