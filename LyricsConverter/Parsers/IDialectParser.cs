using LyricsConverter.Model;

namespace LyricsConverter.Parsers;

public interface IDialectParser<in T>
{
    string Dialect { get; }
    bool CanParse(T input);
    Lyrics Parse(T input);
    Task<Lyrics> ParseAsync(T input, CancellationToken cancellationToken = default);
}