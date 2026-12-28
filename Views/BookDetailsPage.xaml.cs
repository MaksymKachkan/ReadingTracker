using ReadingTracker.Models;

namespace ReadingTracker.Views;

public partial class BookDetailsPage : ContentPage
{
    public BookDetailsPage(Book book)
    {
        InitializeComponent();
        BindingContext = book;
    }
}