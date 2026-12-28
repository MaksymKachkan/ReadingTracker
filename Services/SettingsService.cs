namespace ReadingTracker.Services;

public static class SettingsService
{
    public static readonly string[] Themes =
        ["System", "Light", "Dark"];

    public static string Theme
    {
        get => Preferences.Default.Get("theme", "System");
        set => Preferences.Default.Set("theme", value);
    }

    public static void ApplyTheme()
    {
        if (Application.Current is { } app)
            app.UserAppTheme = Theme switch
            {
                "Light" => AppTheme.Light,
                "Dark" => AppTheme.Dark,
                _ => AppTheme.Unspecified
            };
    }
    public static readonly string[] Sorts =
    ["Recently added", "Title A–Z", "Author A–Z", "Highest rating"];

    public static readonly string[] CoverSizes =
        ["Small", "Medium", "Large"];

    public static string Sort
    {
        get => Preferences.Default.Get("sort", "Recently added");
        set => Preferences.Default.Set("sort", value);
    }

    public static string CoverSize
    {
        get => Preferences.Default.Get("cover_size", "Medium");
        set => Preferences.Default.Set("cover_size", value);
    }

    public static int CoverWidth => CoverSize switch
    {
        "Small" => 100,
        "Large" => 52,
        _ => 76
    };

    public static int Goal
    {
        get => Preferences.Default.Get($"goal_{DateTime.Now.Year}", 12);
        set => Preferences.Default.Set($"goal_{DateTime.Now.Year}", value);
    }
}
