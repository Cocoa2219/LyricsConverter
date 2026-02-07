using LyricsConverter.Parsers.Lrc;
using LyricsConverter.Parsers.Lrc.Dialect;
using LyricsConverter.Parsers.Ttml;
using LyricsConverter.Parsers.Ttml.Dialects;

if (args.Length == 0)
{
    Console.WriteLine("Usage: LyricsConverter <lrc-file-path>");
    Console.WriteLine("Example: LyricsConverter \"C:\\songs\\example.lrc\"");
    return 1;
}

var filePath = args[0];

if (!File.Exists(filePath))
{
    Console.WriteLine($"Error: File '{filePath}' not found.");
    return 1;
}

try
{
    // Create dialect parsers
    var dialectParsers = new List<ITtmlDialectParser>
    {
        // new EnhancedLrcParser(),
        new AmllTtmlParser()
    };

    // Create main LRC parser
    var lrcParser = new TtmlParser(dialectParsers);

    // Parse the file
    using var fileStream = File.OpenRead(filePath);

    if (!lrcParser.CanParse(fileStream))
    {
        Console.WriteLine("Error: The file is not a valid LRC format.");
        return 1;
    }

    var lyrics = lrcParser.Parse(fileStream);

    // Display results
    Console.WriteLine("=== LRC PARSING RESULTS ===");
    Console.WriteLine($"File: {Path.GetFileName(filePath)}");
    Console.WriteLine();

    // Display metadata
    Console.WriteLine("--- METADATA ---");
    if (!string.IsNullOrEmpty(lyrics.Title))
        Console.WriteLine($"Title: {lyrics.Title}");
    if (lyrics.Artists?.Length > 0)
        Console.WriteLine($"Artists: {string.Join(", ", lyrics.Artists)}");
    if (!string.IsNullOrEmpty(lyrics.Album))
        Console.WriteLine($"Album: {lyrics.Album}");
    if (lyrics.Metadata.Songwriters?.Length > 0)
        Console.WriteLine($"Songwriters: {string.Join(", ", lyrics.Metadata.Songwriters)}");
    if (lyrics.Duration.HasValue)
        Console.WriteLine($"Duration: {lyrics.Duration}");

    // Display raw metadata entries
    if (lyrics.Metadata.Raw.RawEntries.Count > 0)
    {
        Console.WriteLine("\n--- RAW METADATA ---");
        foreach (var entry in lyrics.Metadata.Raw.RawEntries)
        {
            Console.WriteLine($"{entry.Key}: {entry.Value}");
        }
    }

    // Display lyrics lines
    Console.WriteLine("\n--- LYRICS ---");
    foreach (var line in lyrics.Lines)
    {
        var endTime = line.EndTimestamp?.ToString(@"mm\:ss\.fff") ?? "??:??.???";
        Console.WriteLine($"[{line.Timestamp:mm\\:ss\\.fff} -> {endTime}] {line.Text}");

        // Show segments for enhanced LRC
        if (line.Segments.Count > 0)
        {
            Console.WriteLine("  Word timings:");
            foreach (var segment in line.Segments)
            {
                var segEndTime = segment.EndTimestamp?.ToString(@"mm\:ss\.fff") ?? "??:??.???";
                Console.WriteLine($"    '{segment.Text}': {segment.StartTimestamp:mm\\:ss\\.fff} -> {segEndTime}");
            }
        }
    }

    Console.WriteLine($"\nTotal lines: {lyrics.Lines.Count}");
    return 0;
}
catch (Exception ex)
{
    Console.WriteLine($"Error parsing LRC file: {ex.Message}");
    return 1;
}

