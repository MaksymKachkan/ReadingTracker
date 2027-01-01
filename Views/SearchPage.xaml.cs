using ReadingTracker.Models;
using ReadingTracker.Services;

namespace ReadingTracker.Views;

public partial class SearchPage : ContentPage
{
    private bool _searching;
    private List<Book> _results = new();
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
        if (_searching)
            return;
        if (string.IsNullOrWhiteSpace(Query.Text))
        {
            Message.Text = "Please enter a title.";
            return;
        }
        _searching = true;

        SearchButton.IsEnabled = false;

        Loading.IsRunning = true;
        Loading.IsVisible = true;

        Message.Text = "Searching...";
        try
        {
            var (books, cached) =
                await Api.SearchAsync(Query.Text);

            _results = books;
            Results.ItemsSource = books;
            if (books.Count == 0)
            {
                Message.Text = "No matching books found.";
            }
            else if (cached)
            {
                Message.Text = $"{books.Count} results - Saved search";
            }
            else
            {
                Message.Text = $"{books.Count} results - Open Library";
            }
        }
        catch (Exception ex)
        {
            Message.Text = $"Search failed: {ex.Message}";
        }
        finally
        {
            Loading.IsRunning = false;
            Loading.IsVisible = false;

            SearchButton.IsEnabled = true;
            _searching = false;
        }
    }

    private async void DetailsClicked(object sender, EventArgs e)
    {
        if (sender is Button { CommandParameter: Book book })
        {
            await Navigation.PushAsync(
                new BookDetailsPage(book)
            );
        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        Results.ItemsSource = null;
        Results.ItemsSource = _results;
    }
    public SearchPage()
    {
        InitializeComponent();
    }
}
