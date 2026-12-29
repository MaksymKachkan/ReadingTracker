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

    private async void SearchClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(Query.Text))
        {
            Message.Text = "Please enter a title.";
            return;
        }

        try
        {
            var (books, cached) =
                await Api.SearchAsync(Query.Text);

            Results.ItemsSource = books;
            Message.Text = $"{books.Count} results";
        }
        catch (Exception ex)
        {
            Message.Text = $"Search failed: {ex.Message}";
        }
    }

    public SearchPage()
    {
        InitializeComponent();
    }
}
