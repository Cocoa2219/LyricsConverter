using System.Text.RegularExpressions;
using LyricsConverter.Model;

namespace LyricsConverter.Parsers.Lrc.Dialect;

public partial class EnhancedLrcParser : ILrcDialectParser
{
    /// <inheritdoc />
    public string Dialect => "enhanced";

    private readonly LrcMetadataParser _metadataParser = new();

    /// <inheritdoc />
    public bool CanParse(string[] input)
    {
        return input.Any(line => EnhancedRegex().IsMatch(line));
    }

    /// <inheritdoc />
    public Lyrics Parse(string[] input)
    {
        var metadata = _metadataParser.Parse(input);
        var timestampedLines = new List<(TimeSpan timestamp, string text, List<LyricsSegment> segments)>();

        for (var i = 0; i < input.Length; i++)
        {
            var line = input[i];
            var lineMatch = LineTimestampRegex().Match(line);
            if (!lineMatch.Success) continue;

            var lineTimestampStr = lineMatch.Groups[1].Value;
            var text = line[lineMatch.Length..].Trim();

            if (!TryParseTimestamp(lineTimestampStr, out var lineTimestamp)) continue;

            var segments = new List<LyricsSegment>();

            if (i + 1 < input.Length)
            {
                var nextLine = input[i + 1];
                var enhancedMatch = EnhancedRegex().Match(nextLine);
                if (enhancedMatch.Success)
                {
                    var content = enhancedMatch.Groups[1].Value;
                    var wordParts = content.Split('|');

                    foreach (var part in wordParts)
                    {
                        var wordMatch = WordTimingRegex().Match(part);
                        if (wordMatch.Success)
                        {
                            var wordText = wordMatch.Groups[1].Value;
                            var startSeconds = double.Parse(wordMatch.Groups[2].Value);
                            var endSeconds = double.Parse(wordMatch.Groups[3].Value);

                            var startTime = TimeSpan.FromSeconds(startSeconds);
                            var endTime = TimeSpan.FromSeconds(endSeconds);

                            segments.Add(new LyricsSegment(wordText, startTime, endTime));
                        }
                    }

                    i++;
                }
            }

            timestampedLines.Add((lineTimestamp, text, segments));
        }

        var lyricLines = new List<LyricsLine>();
        for (var i = 0; i < timestampedLines.Count; i++)
        {
            var (timestamp, text, segments) = timestampedLines[i];
            TimeSpan? endTimestamp = i < timestampedLines.Count - 1
                ? timestampedLines[i + 1].timestamp
                : metadata.Raw.TryGetEntry("length", out var lengthEntry) &&
                  lengthEntry != null && TryParseTimestamp(lengthEntry.Value.Trim(), out var length)
                    ? length
                    : null;

            lyricLines.Add(new LyricsLine(timestamp, text, endTimestamp, segments));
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

    [GeneratedRegex(@"^<([^>]+)>$")]
    private static partial Regex EnhancedRegex();

    [GeneratedRegex(@"^\[(\d{2}:\d{2}\.\d{2,3})\]")]
    private static partial Regex LineTimestampRegex();

    [GeneratedRegex(@"^([^:]+):(\d+\.?\d*):(\d+\.?\d*)$")]
    private static partial Regex WordTimingRegex();
}