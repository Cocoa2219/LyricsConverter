namespace LyricsConverter.Model.Metadata;

public record RawMetadataEntry(string Key, string Value, string Source, string? Namespace = null);