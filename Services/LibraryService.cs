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
}
