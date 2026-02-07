using LyricsConverter.Model;

namespace LyricsConverter.Parsers;

public interface ILyricsParser
{
    string Format { get; }
    bool CanParse(Stream stream);
    Lyrics Parse(Stream stream);
    Task<Lyrics> ParseAsync(Stream stream, CancellationToken cancellationToken = default);
}