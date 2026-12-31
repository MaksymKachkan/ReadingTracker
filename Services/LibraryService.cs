using System.Threading.Channels;
using ReadingTracker.Models;

namespace ReadingTracker.Services;

public sealed class LibraryService(string path)
{
    private readonly Channel<bool> _fileAccess =
        Channel.CreateBounded<bool>(1);

    private async Task<List<LibraryBook>> ReadAsync()
    {
        var books = await JsonStorage.ReadAsync(
            path,
            new List<LibraryBook>()
        );

        bool changed = false;

        foreach (var book in books)
        {
            if (book.Id == Guid.Empty)
            {
                book.Id = Guid.NewGuid();
                changed = true;
            }
        }

        if (changed)
        {
            await JsonStorage.WriteAsync(path, books);
        }

        return books;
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
    public async Task<LibraryBook> SaveAsync(Book book)
    {
        if (book == null || string.IsNullOrWhiteSpace(book.Key))
        {
            throw new ArgumentException(
                "Book must have a valid Open Library key."
            );
        }
        await _fileAccess.Writer.WriteAsync(true);

        try
        {
            var books = await ReadAsync();

            var record = new LibraryBook
            {
                Id = Guid.NewGuid(),
                Book = book,
                Status = ReadingStatus.WantToRead,
                CurrentPage = 0,
                AddedOn = DateTime.Now
            };

            books.Add(record);

            await JsonStorage.WriteAsync(path, books);

            return record;
        }
        finally
        {
            _fileAccess.Reader.TryRead(out _);
        }
    }
    public async Task<bool> RemoveAsync(Guid id)
    {
        await _fileAccess.Writer.WriteAsync(true);

        try
        {
            var books = await ReadAsync();

            var book = books.FirstOrDefault(b => b.Id == id);

            if (book == null)
            {
                return false;
            }

            books.Remove(book);

            await JsonStorage.WriteAsync(path, books);

            return true;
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

        return sort switch
        {
            "Title A–Z" =>
                books.OrderBy(b => b.Book.DisplayTitle,
                    StringComparer.CurrentCultureIgnoreCase),

            "Author A–Z" =>
                books.OrderBy(b => b.Book.AuthorText,
                    StringComparer.CurrentCultureIgnoreCase),

            "Highest rating" =>
                books.OrderByDescending(b => b.Rating ?? 0)
                     .ThenBy(b => b.Book.DisplayTitle),

            _ => books.OrderByDescending(b => b.AddedOn)
        };
    }

}
