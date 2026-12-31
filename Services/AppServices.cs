namespace ReadingTracker.Services;

public static class AppServices
{
    public static LibraryService Library { get; } =
        new LibraryService(
            Path.Combine(
                FileSystem.AppDataDirectory,
                "library.json"
            )
        );
}
