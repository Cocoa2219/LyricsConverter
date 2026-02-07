using System.Text.RegularExpressions;
using LyricsConverter.Model;

namespace LyricsConverter.Parsers.Lrc;

public partial class LrcParser(IList<ILrcDialectParser> dialectParsers) : ILyricsParser
{
    /// <inheritdoc />
    public string Format => "lrc";

    /// <inheritdoc />
    public bool CanParse(Stream stream)
    {
        var originalPosition = stream.Position;

        try
        {
            using var reader = new StreamReader(stream, leaveOpen: true);
            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();
                if (line != null && line.Contains('[') && LrcTimestampRegex().IsMatch(line))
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
        using var reader = new StreamReader(stream, leaveOpen: true);
        var lines = reader.ReadToEnd()
            .Split(["\r\n", "\n"], StringSplitOptions.None)
            .Select(line => line.Trim())
            .Where(line => !string.IsNullOrEmpty(line))
            .ToArray();

        var parser = dialectParsers.FirstOrDefault(p => p.CanParse(lines)) ?? throw new NotSupportedException("No suitable LRC dialect parser found.");
        return parser.Parse(lines);
    }

    /// <inheritdoc />
    public Task<Lyrics> ParseAsync(Stream stream, CancellationToken cancellationToken = default)
    {
        using var reader = new StreamReader(stream, leaveOpen: true);
        var lines = reader.ReadToEnd()
            .Split(["\r\n", "\n"], StringSplitOptions.None)
            .Select(line => line.Trim())
            .Where(line => !string.IsNullOrEmpty(line))
            .ToArray();

        var parser = dialectParsers.FirstOrDefault(p => p.CanParse(lines)) ?? throw new NotSupportedException("No suitable LRC dialect parser found.");
        return parser.ParseAsync(lines, cancellationToken);
    }

    [GeneratedRegex(@"\[\d{1,2}:\d{2}(\.\d{1,3})?\]")]
    private static partial Regex LrcTimestampRegex();
}