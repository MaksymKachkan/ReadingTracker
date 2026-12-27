using System.Text.Json;
namespace ReadingTracker.Services;

// Writes to a temporary file before replacing the previous saved data.
public static class JsonStorage
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public static async Task<T> ReadAsync<T>(string path, T fallback)
    {
        if (!File.Exists(path)) return fallback;
        await using var stream = File.OpenRead(path);
        return await JsonSerializer.DeserializeAsync<T>(stream, Options)
            ?? throw new InvalidDataException("Saved JSON was empty.");
    }

    public static async Task WriteAsync<T>(string path, T data)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        string temporary = path + ".tmp";
        try
        {
            await using (var stream = File.Create(temporary))
                await JsonSerializer.SerializeAsync(stream, data, Options);
            File.Move(temporary, path, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporary)) File.Delete(temporary);
        }
    }
}
