using System;
using System.Diagnostics;
using System.Reflection;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Teachers_report.Views;

public partial class AboutWindow : Window
{
    private const string RepositoryUrl =
        "https://github.com/XRfoxyXR/Teachers-report";

    public AboutWindow()
    {
        InitializeComponent();

        var assembly = typeof(AboutWindow).Assembly;

        var version = assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
            ?.InformationalVersion
            .Split('+')[0];

        VersionText.Text = $"Версия {version ?? "1.0.0"}";
    }

    private void GitHub_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = RepositoryUrl,
                UseShellExecute = true
            });
        }
        catch (Exception)
        {
            VersionText.Text = "Не удалось открыть браузер";
        }
    }

    private void Close_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}