using System.Net;
using System.Net.Http.Json;
using ReadingTracker.Models;

namespace ReadingTracker.Services;

public sealed class CachedSearch
{
    public List<Book> Books { get; set; } = new();
    public DateTime StoredUtc { get; set; }
}

public sealed class OpenLibraryService
{
    private readonly HttpClient _client;
    private readonly string _cachePath;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private Dictionary<string, CachedSearch>? _cache;
    private DateTime _nextRequestUtc = DateTime.MinValue;

    public OpenLibraryService(HttpClient client, string cachePath)
    {
        _client = client;
        _client.DefaultRequestHeaders.UserAgent.ParseAdd("ReadingTracker/1.0");
        _cachePath = cachePath;
    }

    public async Task<(List<Book> Books, bool Cached)> SearchAsync(string title)
    {
        title = title.Trim();
        if (title.Length == 0) return (new(), false);
        string key = title.ToLowerInvariant();
        await _gate.WaitAsync();
        try
        {
            if (_cache == null)
            {
                try { _cache = await JsonStorage.ReadAsync(_cachePath, new Dictionary<string, CachedSearch>()); }
                catch (Exception ex) when (ex is IOException or System.Text.Json.JsonException)
                {
                    // A broken search cache can be rebuilt. It is not personal reading data.
                    _cache = new();
                }
            }

            if (_cache.TryGetValue(key, out var saved)) return (saved.Books, true);

            // One search at a time; even a failed request is followed by a delay.
            var delay = _nextRequestUtc - DateTime.UtcNow;
            if (delay > TimeSpan.Zero) await Task.Delay(delay);
            _nextRequestUtc = DateTime.UtcNow.AddSeconds(1.1);

            string url = "https://openlibrary.org/search.json?title=" + Uri.EscapeDataString(title)
                + "&fields=key,title,author_name,first_publish_year,cover_i,edition_count&limit=20";
            using var response = await _client.GetAsync(url);
            if (response.StatusCode == HttpStatusCode.TooManyRequests)
                throw new HttpRequestException("Open Library is busy. Please wait a moment before searching again.");
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<SearchResponse>();
            var books = (result?.Docs ?? new()).Where(b => !string.IsNullOrWhiteSpace(b.Key))
                .DistinctBy(b => b.Key).Take(20).ToList();
            _cache[key] = new CachedSearch { Books = books, StoredUtc = DateTime.UtcNow };
            // Keep at most 50 searches, not a bulk copy of the catalogue.
            if (_cache.Count > 50)
                _cache.Remove(_cache.MinBy(pair => pair.Value.StoredUtc).Key);
            await JsonStorage.WriteAsync(_cachePath, _cache);
            return (books, false);
        }
        finally { _gate.Release(); }
    }
}
