using ReadingTracker.Models;
using ReadingTracker.Services;

namespace ReadingTracker.Views;

internal static class BookActions
{
    public static async Task AddAsync(Page page, Button button, Book book)
    {
        if (!button.IsEnabled)
            return;

        button.IsEnabled = false;
        try
        {
            await AppServices.Library.SaveAsync(book);
            await page.DisplayAlertAsync("Saved", book.DisplayTitle, "OK");
        }
        catch (Exception ex)
        {
            await page.DisplayAlertAsync("Library error", ex.Message, "OK");
        }
        finally
        {
            button.IsEnabled = true;
        }
    }
}
