using System.Threading.Channels;
using ReadingTracker.Models;

namespace ReadingTracker.Services;

public sealed class LibraryService(string path)
{
    private readonly Channel<bool> _fileAccess =
        Channel.CreateBounded<bool>(1);

    private Task<List<LibraryBook>> ReadAsync()
    {
        return JsonStorage.ReadAsync(
            path,
            new List<LibraryBook>()
        );
    }
    public async Task<List<LibraryBook>> GetBooksAsync()
    {
        await _fileAccess.Writer.WriteAsync(true);

        try
        {
            return await ReadAsync();
        }
        finally
        {
            _fileAccess.Reader.TryRead(out _);
        }
    }
    public static IEnumerable<LibraryBook> Filter(
    IEnumerable<LibraryBook> books,
    string? query,
    ReadingStatus? status,
    string sort)
    {
        if (status.HasValue)
        {
            books = books.Where(b => b.Status == status.Value);
        }

        if (!string.IsNullOrWhiteSpace(query))
        {
            query = query.Trim();

            books = books.Where(b =>
                b.Book.DisplayTitle.Contains(
                    query,
                    StringComparison.OrdinalIgnoreCase)
                ||
                b.Book.AuthorText.Contains(
                    query,
                    StringComparison.OrdinalIgnoreCase));
        }

        return books;
    }
}
