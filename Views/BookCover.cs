using ReadingTracker.Services;

namespace ReadingTracker.Views;

public sealed class BookCover : Grid
{
    public static readonly BindableProperty CoverUrlProperty =
    BindableProperty.Create(
        nameof(CoverUrl),
        typeof(string),
        typeof(BookCover),
        null,
        propertyChanged: (bindable, _, value) =>
            ((BookCover)bindable).UpdateImage(value as string));

    public string? CoverUrl
    {
        get => (string?)GetValue(CoverUrlProperty);
        set => SetValue(CoverUrlProperty, value);
    }

    private readonly Image _image = new()
    {
        Aspect = Aspect.AspectFit
    };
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
        Children.Add(_image);
    }

    private void UpdateImage(string? url)
    {
        _image.Source =
            Uri.TryCreate(url, UriKind.Absolute, out var uri)
                ? new UriImageSource
                {
                    Uri = uri,
                    CachingEnabled = true,
                    CacheValidity = TimeSpan.FromDays(7)
                }
                : null;
    }
}