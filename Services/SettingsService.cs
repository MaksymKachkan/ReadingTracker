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
}
