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

    private async void SearchClicked(object? sender, EventArgs e)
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

        ResultSort.IsVisible = false;
        Loading.IsRunning = true;
        Loading.IsVisible = true;

        Message.Text = "Searching...";
        try
        {
            var (books, cached) =
                await Api.SearchAsync(Query.Text);

            _results = books;
            ShowResults();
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
            _results = new();
            ShowResults();
            Message.Text = $"Search failed: {ex.Message}";
        }
        finally
        {
            Loading.IsRunning = false;
            Loading.IsVisible = false;

            ResultSort.IsVisible = _results.Count > 1;
            SearchButton.IsEnabled = true;
            _searching = false;
        }
    }

    private async void AddClicked(object? sender, EventArgs e)
    {
        if (sender is Button button && button.BindingContext is Book book)
            await BookActions.AddAsync(this, button, book);
    }

    private async void DetailsClicked(object? sender, EventArgs e)
    {
        if (sender is Button { CommandParameter: Book book })
        {
            await Navigation.PushAsync(
                new BookDetailsPage(book)
            );
        }
    }

    private void ResultSortChanged(object? sender, EventArgs e) => ShowResults();

    private void ShowResults()
    {
        // Sort a copy locally, leaving Open Library relevance and cached results intact.
        Results.ItemsSource = ResultSort.SelectedIndex switch
        {
            1 => _results.OrderBy(b => b.DisplayTitle, StringComparer.CurrentCultureIgnoreCase).ToList(),
            2 => _results.OrderBy(b => b.AuthorText, StringComparer.CurrentCultureIgnoreCase).ToList(),
            3 => _results.OrderByDescending(b => b.FirstPublishYear).ToList(),
            _ => _results
        };
    }
    private async void DetailsClicked(object? sender, EventArgs e)
    {
        if (sender is Button { CommandParameter: Book book })
        {
            await Navigation.PushAsync(
                new BookDetailsPage(book)
            );
        }
    }
    public SearchPage()
    {
        InitializeComponent();
        ResultSort.ItemsSource = new[] { "Relevance", "Title A–Z", "Author A–Z", "Newest first" };
        ResultSort.SelectedIndex = 0;
    }
}
