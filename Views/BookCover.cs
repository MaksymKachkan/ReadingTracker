using ReadingTracker.Services;

namespace ReadingTracker.Views;

public sealed class BookCover : Grid
{
    public BookCover()
    {
        WidthRequest = SettingsService.CoverWidth;
        HeightRequest = SettingsService.CoverWidth * 1.5;
        VerticalOptions = LayoutOptions.Start;
        BackgroundColor = Color.FromArgb("#DDE3D9");

        Children.Add(new Label
        {
            Text = "No cover",
            TextColor = Color.FromArgb("#52665A"),
            FontSize = 11,
            HorizontalTextAlignment = TextAlignment.Center,
            VerticalTextAlignment = TextAlignment.Center
        });
    }
}