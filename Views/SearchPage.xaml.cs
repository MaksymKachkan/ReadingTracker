using ReadingTracker.Models;
using ReadingTracker.Services;

namespace ReadingTracker.Views;

public partial class SearchPage : ContentPage
{
    private static readonly OpenLibraryService Api = new(
        new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(25)
        },
        Path.Combine(
            FileSystem.AppDataDirectory,
            "search-cache.json"
        )
    );

    public SearchPage()
    {
        InitializeComponent();
    }
}
