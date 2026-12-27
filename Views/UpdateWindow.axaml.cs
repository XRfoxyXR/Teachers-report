using System;
using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Teachers_report.Services;

namespace Teachers_report.Views;

public partial class UpdateWindow : Window
{
    public UpdateWindow()
    {
        InitializeComponent();
    }

    public UpdateWindow(UpdateResult result) : this()
    {
        CurrentVersionText.Text =
            result.CurrentVersion.ToString();

        LatestVersionText.Text =
            result.LatestVersion?.ToString() ?? "—";

        switch (result.Status)
        {
            case UpdateStatus.UpdateAvailable:

                StatusTitle.Text =
                    "Доступно обновление";

                StatusDescription.Text =
                    "Вышла новая версия приложения. " +
                    "Вы можете ознакомиться с изменениями " +
                    "и скачать её на GitHub.";

                CloseButton.Content = "Позже";

                break;

            case UpdateStatus.UpToDate:

                StatusTitle.Text =
                    "Обновлений нет";

                StatusDescription.Text =
                    "У вас установлена актуальная версия приложения.";

                HideDownloadButton();

                break;

            case UpdateStatus.NoRelease:

                StatusTitle.Text =
                    "Релизы не найдены";

                StatusDescription.Text =
                    "Не удалось найти опубликованную " +
                    "стабильную версию приложения на GitHub.";

                HideDownloadButton();
                HideLatestVersion();

                break;

            case UpdateStatus.Error:

                StatusTitle.Text =
                    "Ошибка проверки";

                StatusDescription.Text =
                    "Не удалось проверить наличие обновлений. " +
                    "Проверьте подключение к интернету " +
                    "или повторите попытку позже.";

                HideDownloadButton();
                HideLatestVersion();

                break;
        }
    }

    private void HideDownloadButton()
    {
        DownloadButton.IsVisible = false;

        Grid.SetColumnSpan(CloseButton, 2);

        CloseButton.Classes.Add("primary");
    }

    private void HideLatestVersion()
    {
        LatestVersionLabel.IsVisible = false;
        LatestVersionText.IsVisible = false;
    }

    private void Download_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = UpdateService.ReleasesUrl,
                UseShellExecute = true
            });

            Close();
        }
        catch (Exception)
        {
            ErrorText.Text =
                "Не удалось открыть браузер.\n" +
                UpdateService.ReleasesUrl;

            ErrorText.IsVisible = true;
        }
    }

    private void Close_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}