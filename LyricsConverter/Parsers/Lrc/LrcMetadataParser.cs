using System.Text.RegularExpressions;
using LyricsConverter.Model.Metadata;

namespace LyricsConverter.Parsers.Lrc;

public partial class LrcMetadataParser : IMetadataParser<string[]>
{
    public MetadataStore Parse(string[] lines)
    {
        var rawEntries = new List<RawMetadataEntry>();
        string? title = null;
        string[]? artist = null;
        string? album = null;
        var songwriters = new List<string>();

        foreach (var line in lines)
        {
            var match = MetadataRegex().Match(line);
            if (!match.Success) continue;

            var key = match.Groups[1].Value.ToLowerInvariant();
            var value = match.Groups[2].Value;

            rawEntries.Add(new RawMetadataEntry(
                Key: key,
                Value: value,
                Source: "lrc"
            ));

            switch (key)
            {
                case "ti":
                    title = value;
                    break;
                case "ar":
                    artist = [value];
                    break;
                case "al":
                    album = value;
                    break;
                case "au":
                    songwriters.Add(value);
                    break;
            }
        }

        var raw = new RawMetadata
        {
            RawEntries = rawEntries
        };

        return new MetadataStore(raw)
        {
            Title = title,
            Artists = artist,
            Album = album,
            Songwriters = songwriters.Count > 0 ? songwriters.ToArray() : null
        };
    }

    [GeneratedRegex(@"^\[([a-z]+):(.+)\]$", RegexOptions.IgnoreCase)]
    private static partial Regex MetadataRegex();
}
