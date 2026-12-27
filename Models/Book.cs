using System.Text.Json.Serialization;

namespace ReadingTracker.Models;

// This model maps only the six requested Open Library fields.
public sealed class Book
{
    [JsonPropertyName("key")] public string Key { get; set; } = "";
    [JsonPropertyName("title")] public string? Title { get; set; }
    [JsonPropertyName("author_name")] public List<string>? Authors { get; set; }
    [JsonPropertyName("first_publish_year")] public int? FirstPublishYear { get; set; }
    [JsonPropertyName("cover_i")] public int? CoverId { get; set; }
    [JsonPropertyName("edition_count")] public int? EditionCount { get; set; }

    [JsonIgnore] public string DisplayTitle => string.IsNullOrWhiteSpace(Title) ? "Untitled book" : Title;
    [JsonIgnore] public string AuthorText => Authors is { Count: > 0 } ? string.Join(", ", Authors) : "Unknown author";
    [JsonIgnore] public string YearText => FirstPublishYear?.ToString() ?? "Year unknown";
    [JsonIgnore] public string EditionText => EditionCount?.ToString() ?? "Unknown";
    [JsonIgnore] public string? CoverUrl => CoverId is > 0 ? $"https://covers.openlibrary.org/b/id/{CoverId}-M.jpg?default=false" : null;
}

public sealed class SearchResponse
{
    [JsonPropertyName("docs")] public List<Book>? Docs { get; set; }
}
