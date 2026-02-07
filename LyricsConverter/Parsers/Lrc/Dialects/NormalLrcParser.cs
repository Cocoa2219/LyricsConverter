using System.Text.RegularExpressions;
using LyricsConverter.Model;

namespace LyricsConverter.Parsers.Lrc.Dialect;

public partial class NormalLrcParser : ILrcDialectParser
{
    /// <inheritdoc />
    public string Dialect => "normal";

    private readonly LrcMetadataParser _metadataParser = new();

    /// <inheritdoc />
    public bool CanParse(string[] input)
    {
        return input.Any(l => NormalRegex().IsMatch(l));
    }

    /// <inheritdoc />
    public Lyrics Parse(string[] input)
    {
        var metadata = _metadataParser.Parse(input);
        var timestampedLines = new List<(TimeSpan timestamp, string text)>();

        foreach (var line in input)
        {
            var match = NormalRegex().Match(line);
            if (!match.Success) continue;

            var timestampStr = match.Value[1..match.Value.IndexOf(']')];
            var text = match.Value[(match.Value.IndexOf(']') + 1)..].Trim();

            if (TryParseTimestamp(timestampStr, out var timestamp))
            {
                timestampedLines.Add((timestamp, text));
            }
        }

        var lyricLines = new List<LyricsLine>();
        for (var i = 0; i < timestampedLines.Count; i++)
        {
            var (timestamp, text) = timestampedLines[i];
            TimeSpan? endTimestamp = i < timestampedLines.Count - 1
                ? timestampedLines[i + 1].timestamp
                : metadata.Raw.TryGetEntry("length", out var lengthEntry) &&
                  TryParseTimestamp(lengthEntry?.Value.Trim(), out var length)
                    ? length
                    : null;

            lyricLines.Add(new LyricsLine(timestamp, text, endTimestamp));
        }

        return new Lyrics(metadata, lyricLines.ToArray());
    }

    /// <inheritdoc />
    public Task<Lyrics> ParseAsync(string[] input, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Parse(input));
    }

    private static bool TryParseTimestamp(string? timestampStr, out TimeSpan timestamp)
    {
        timestamp = TimeSpan.Zero;
        if (string.IsNullOrEmpty(timestampStr)) return false;

        return TimeSpan.TryParseExact(timestampStr, @"mm\:ss\.fff", null, out timestamp) ||
               TimeSpan.TryParseExact(timestampStr, @"mm\:ss\.ff", null, out timestamp) ||
               TimeSpan.TryParseExact(timestampStr, @"mm\:ss\.f", null, out timestamp) ||
               TimeSpan.TryParseExact(timestampStr, @"mm\:ss", null, out timestamp) ||
               TimeSpan.TryParseExact(timestampStr, @"m\:ss", null, out timestamp);
    }

    [GeneratedRegex(@"^\[\d{2}:\d{2}\.\d+\].*")]
    private static partial Regex NormalRegex();

    [GeneratedRegex(@"<[^:>]+:\d+(?:\.\d+)?:\d+(?:\.\d+)?(?:\|[^:>]+:\d+(?:\.\d+)?:\d+(?:\.\d+)?)*>")]
    private static partial Regex EnhancedRegex();
}