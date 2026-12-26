using Avalonia;
using Avalonia.Styling;
using Teachers_report.Models;

namespace Teachers_report.Services;

public static class ThemeService
{
    public static AppTheme CurrentTheme =>
        SettingsService.Current.Theme;


    // Применение сохранённой темы

    public static void Initialize()
    {
        Apply(CurrentTheme);
    }


    // Изменение и сохранение темы

    public static bool SetTheme(AppTheme theme)
    {
        SettingsService.Current.Theme = theme;

        Apply(theme);

        return SettingsService.Save();
    }


    // Применение темы оформления

    private static void Apply(AppTheme theme)
    {
        if (Application.Current is null)
            return;

        Application.Current.RequestedThemeVariant =
            theme switch
            {
                AppTheme.Light => ThemeVariant.Light,

                AppTheme.Dark => ThemeVariant.Dark,

                _ => ThemeVariant.Default
            };
    }
}