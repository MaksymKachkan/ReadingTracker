using ReadingTracker.Models;

namespace ReadingTracker.Views;

public partial class BookDetailsPage : ContentPage
{
    public BookDetailsPage(Book book)
    {
        InitializeComponent();
        BindingContext = book;
    }

    private async void AddClicked(object? sender, EventArgs e)
    {
        if (sender is Button button && BindingContext is Book book)
        {
            await BookActions.AddAsync(this, button, book);
        }
    }
}