using System;
using System.ComponentModel;
using System.IO;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Teachers_report.Models;
using Teachers_report.Services;
using Teachers_report.ViewModels;

namespace Teachers_report.Views;

public partial class MainWindow : Window
{
    private IStorageFile? currentFile;

    private MainWindowViewModel? observedViewModel;

    private bool isFileOperationRunning;

    private bool allowClose;

    private bool _isCheckingUpdates;

    private MainWindowViewModel? ViewModel =>
        DataContext as MainWindowViewModel;


    // Поддерживаемые форматы файлов

    private static readonly FilePickerFileType ProjectFileType =
        new("Отчёт преподавателя")
        {
            Patterns = new[] { "*.trp" }
        };

    private static readonly FilePickerFileType ExcelFileType =
        new("Книга Excel")
        {
            Patterns = new[] { "*.xlsx" }
        };

    private static readonly FilePickerFileType PdfFileType =
        new("Документ PDF")
        {
            Patterns = new[] { "*.pdf" }
        };


    // Действия при наличии несохранённых изменений

    private enum UnsavedChangesAction
    {
        Cancel,
        Save,
        Discard
    }


    public MainWindow()
    {
        InitializeComponent();

        DataContextChanged += OnDataContextChanged;

        Closing += OnWindowClosing;

        Opened += CheckUpdatesOnStartup;

        ObserveViewModel();
    }


    // Отслеживание ViewModel

    private void OnDataContextChanged(
        object? sender,
        EventArgs e)
    {
        ObserveViewModel();
    }


    private void ObserveViewModel()
    {
        if (observedViewModel is not null)
        {
            observedViewModel.PropertyChanged -=
                OnViewModelPropertyChanged;
        }

        observedViewModel = ViewModel;

        if (observedViewModel is not null)
        {
            observedViewModel.PropertyChanged +=
                OnViewModelPropertyChanged;
        }

        UpdateWindowTitle();
    }


    private void OnViewModelPropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName ==
            nameof(MainWindowViewModel.IsDirty))
        {
            UpdateWindowTitle();
        }
    }


    // Создание нового отчёта

    private async void NewReport_Click(
        object? sender,
        RoutedEventArgs e)
    {
        await ExecuteFileOperationAsync(async () =>
        {
            if (ViewModel is null)
                return;

            if (!await ConfirmUnsavedChangesAsync())
                return;

            ViewModel.CreateNewReport();

            currentFile = null;

            UpdateWindowTitle();
        });
    }


    // Открытие отчёта

    private async void OpenReport_Click(
        object? sender,
        RoutedEventArgs e)
    {
        await ExecuteFileOperationAsync(async () =>
        {
            if (ViewModel is null)
                return;

            if (!await ConfirmUnsavedChangesAsync())
                return;

            var files = await StorageProvider.OpenFilePickerAsync(
                new FilePickerOpenOptions
                {
                    Title = "Открыть отчёт",

                    AllowMultiple = false,

                    FileTypeFilter = new[]
                    {
                        ProjectFileType
                    }
                });

            if (files.Count == 0)
                return;

            var file = files[0];

            await using var stream =
                await file.OpenReadAsync();

            var report =
                await ProjectService.LoadAsync(stream);

            ViewModel.LoadFromModel(report);

            currentFile = file;

            ViewModel.MarkAsSaved();

            UpdateWindowTitle();
        });
    }


    // Сохранение отчёта

    private async void SaveReport_Click(
        object? sender,
        RoutedEventArgs e)
    {
        await ExecuteFileOperationAsync(async () =>
        {
            await SaveAsync();
        });
    }


    private async void SaveReportAs_Click(
        object? sender,
        RoutedEventArgs e)
    {
        await ExecuteFileOperationAsync(async () =>
        {
            await SaveAsAsync();
        });
    }


    private async Task<bool> SaveAsync()
    {
        if (currentFile is null)
        {
            return await SaveAsAsync();
        }

        return await SaveToFileAsync(currentFile);
    }


    private async Task<bool> SaveAsAsync()
    {
        if (ViewModel is null)
            return false;

        var report = ViewModel.ToModel();

        var file = await StorageProvider.SaveFilePickerAsync(
            new FilePickerSaveOptions
            {
                Title = "Сохранить отчёт",

                SuggestedFileName =
                    ReportFileNameService.Generate(
                        report,
                        "trp"),

                DefaultExtension = "trp",

                ShowOverwritePrompt = true,

                FileTypeChoices = new[]
                {
                    ProjectFileType
                }
            });

        if (file is null)
            return false;

        return await SaveToFileAsync(file);
    }


    private async Task<bool> SaveToFileAsync(
        IStorageFile file)
    {
        var viewModel = ViewModel;

        if (viewModel is null)
            return false;

        var report = viewModel.ToModel();

        string state = viewModel.CaptureState();

        using var buffer = new MemoryStream();

        await ProjectService.SaveAsync(
            buffer,
            report);

        await WriteBufferToFileAsync(
            file,
            buffer);

        currentFile = file;

        viewModel.MarkAsSaved(state);

        UpdateWindowTitle();

        return true;
    }


    // Экспорт в Excel

    private async void ExportExcel_Click(
        object? sender,
        RoutedEventArgs e)
    {
        await ExecuteFileOperationAsync(async () =>
        {
            await ExportReportAsync(
                "Экспорт отчёта в Excel",
                "xlsx",
                ExcelFileType,
                ExcelExportService.Export);
        });
    }


    // Экспорт в PDF

    private async void ExportPdf_Click(
        object? sender,
        RoutedEventArgs e)
    {
        await ExecuteFileOperationAsync(async () =>
        {
            await ExportReportAsync(
                "Экспорт отчёта в PDF",
                "pdf",
                PdfFileType,
                PdfExportService.Export);
        });
    }


    // Общий метод экспорта

    private async Task ExportReportAsync(
        string title,
        string extension,
        FilePickerFileType fileType,
        Action<Stream, Report> exportAction)
    {
        if (ViewModel is null)
            return;

        var report = ViewModel.ToModel();

        var file = await StorageProvider.SaveFilePickerAsync(
            new FilePickerSaveOptions
            {
                Title = title,

                SuggestedFileName =
                    ReportFileNameService.Generate(
                        report,
                        extension),

                DefaultExtension = extension,

                ShowOverwritePrompt = true,

                FileTypeChoices = new[]
                {
                    fileType
                }
            });

        if (file is null)
            return;

        using var buffer = new MemoryStream();

        await Task.Run(() =>
        {
            exportAction(buffer, report);
        });

        await WriteBufferToFileAsync(
            file,
            buffer);
    }


    // Запись подготовленных данных в файл

    private static async Task WriteBufferToFileAsync(
        IStorageFile file,
        MemoryStream buffer)
    {
        buffer.Position = 0;

        await using var stream =
            await file.OpenWriteAsync();

        if (stream.CanSeek)
        {
            stream.Position = 0;

            stream.SetLength(0);
        }

        await buffer.CopyToAsync(stream);

        await stream.FlushAsync();
    }


    // Проверка несохранённых изменений

    private async Task<bool> ConfirmUnsavedChangesAsync()
    {
        if (ViewModel is null || !ViewModel.IsDirty)
            return true;

        var action =
            await ShowUnsavedChangesDialogAsync();

        switch (action)
        {
            case UnsavedChangesAction.Save:

                if (!await SaveAsync())
                    return false;

                return ViewModel is not null &&
                       !ViewModel.IsDirty;

            case UnsavedChangesAction.Discard:

                return true;

            default:

                return false;
        }
    }


    // Диалог несохранённых изменений

    private async Task<UnsavedChangesAction>
        ShowUnsavedChangesDialogAsync()
    {
        var saveButton = new Button
        {
            Content = "Сохранить"
        };

        saveButton.Classes.Add("primary");

        var discardButton = new Button
        {
            Content = "Не сохранять"
        };

        var cancelButton = new Button
        {
            Content = "Отмена"
        };

        var dialog = new Window
        {
            Title = "Несохранённые изменения",

            Width = 480,

            SizeToContent = SizeToContent.Height,

            CanResize = false,

            WindowStartupLocation =
                WindowStartupLocation.CenterOwner,

            Content = new StackPanel
            {
                Margin = new Thickness(20),

                Spacing = 20,

                Children =
                {
                    new TextBlock
                    {
                        Text = "Отчёт был изменён.",

                        FontSize = 18,

                        FontWeight = FontWeight.SemiBold
                    },

                    new TextBlock
                    {
                        Text =
                            "Сохранить изменения перед продолжением?",

                        TextWrapping = TextWrapping.Wrap
                    },

                    new StackPanel
                    {
                        Orientation =
                            Orientation.Horizontal,

                        HorizontalAlignment =
                            HorizontalAlignment.Right,

                        Spacing = 8,

                        Children =
                        {
                            saveButton,

                            discardButton,

                            cancelButton
                        }
                    }
                }
            }
        };

        saveButton.Click += (_, _) =>
            dialog.Close(UnsavedChangesAction.Save);

        discardButton.Click += (_, _) =>
            dialog.Close(UnsavedChangesAction.Discard);

        cancelButton.Click += (_, _) =>
            dialog.Close(UnsavedChangesAction.Cancel);

        return await dialog.ShowDialog<UnsavedChangesAction>(
            this);
    }


    // Безопасное выполнение файловых операций

    private async Task ExecuteFileOperationAsync(
        Func<Task> operation)
    {
        if (isFileOperationRunning)
            return;

        isFileOperationRunning = true;

        try
        {
            await operation();
        }
        catch (Exception exception)
        {
            await ShowErrorAsync(exception.Message);
        }
        finally
        {
            isFileOperationRunning = false;
        }
    }


    // Отображение ошибок

    private async Task ShowErrorAsync(
        string message)
    {
        var closeButton = new Button
        {
            Content = "Закрыть",

            HorizontalAlignment =
                HorizontalAlignment.Right
        };

        closeButton.Classes.Add("primary");

        var dialog = new Window
        {
            Title = "Ошибка",

            Width = 450,

            SizeToContent = SizeToContent.Height,

            CanResize = false,

            WindowStartupLocation =
                WindowStartupLocation.CenterOwner,

            Content = new StackPanel
            {
                Margin = new Thickness(20),

                Spacing = 16,

                Children =
                {
                    new TextBlock
                    {
                        Text =
                            "Не удалось выполнить операцию.",

                        FontWeight = FontWeight.SemiBold
                    },

                    new TextBlock
                    {
                        Text = message,

                        TextWrapping = TextWrapping.Wrap
                    },

                    closeButton
                }
            }
        };

        closeButton.Click += (_, _) =>
            dialog.Close();

        await dialog.ShowDialog(this);
    }


    // Переключение темы оформления

    private async void SystemTheme_Click(
        object? sender,
        RoutedEventArgs e)
    {
        await ChangeThemeAsync(AppTheme.System);
    }


    private async void LightTheme_Click(
        object? sender,
        RoutedEventArgs e)
    {
        await ChangeThemeAsync(AppTheme.Light);
    }


    private async void DarkTheme_Click(
        object? sender,
        RoutedEventArgs e)
    {
        await ChangeThemeAsync(AppTheme.Dark);
    }


    // Изменение и сохранение темы

    private async Task ChangeThemeAsync(AppTheme theme)
    {
        if (!ThemeService.SetTheme(theme))
        {
            await ShowErrorAsync(
                "Тема изменена, но не удалось сохранить настройки.");
        }
    }


    // Обновление заголовка окна

    private void UpdateWindowTitle()
    {
        string fileName =
            currentFile?.Name ?? "Новый отчёт";

        string dirtyMarker =
            ViewModel?.IsDirty == true
                ? " *"
                : string.Empty;

        Title =
            $"Отчёт преподавателя — {fileName}{dirtyMarker}";
    }


    // Автоматическая проверка обновлений при запуске

    private async void CheckUpdatesOnStartup(
        object? sender,
        EventArgs e)
    {
        Opened -= CheckUpdatesOnStartup;

        await Task.Delay(3000);

        if (!IsVisible)
            return;

        await CheckForUpdatesAsync(false);
    }


    // Ручная проверка обновлений

    private async void CheckUpdates_Click(
        object? sender,
        RoutedEventArgs e)
    {
        await CheckForUpdatesAsync(true);
    }


    // Общая логика проверки обновлений

    private async Task CheckForUpdatesAsync(
        bool manualCheck)
    {
        if (_isCheckingUpdates)
            return;

        _isCheckingUpdates = true;

        CheckUpdatesMenuItem.IsEnabled = false;

        CheckUpdatesMenuItem.Header =
            "Проверка обновлений...";

        try
        {
            var result =
                await UpdateService.CheckAsync();

            if (!IsVisible)
                return;

            if (!manualCheck &&
                result.Status != UpdateStatus.UpdateAvailable)
            {
                return;
            }

            var window = new UpdateWindow(result);

            await window.ShowDialog(this);
        }
        catch (Exception exception)
        {
            if (manualCheck && IsVisible)
            {
                await ShowErrorAsync(
                    "Не удалось проверить наличие обновлений.\n\n" +
                    exception.Message);
            }
        }
        finally
        {
            _isCheckingUpdates = false;

            CheckUpdatesMenuItem.IsEnabled = true;

            CheckUpdatesMenuItem.Header =
                "Проверить обновления";
        }
    }


    // О программе

    private async void About_Click(
        object? sender,
        RoutedEventArgs e)
    {
        var window = new AboutWindow();

        await window.ShowDialog(this);
    }


    // Закрытие приложения

    private async void OnWindowClosing(
        object? sender,
        WindowClosingEventArgs e)
    {
        if (allowClose)
            return;

        if (isFileOperationRunning)
        {
            e.Cancel = true;

            return;
        }

        if (ViewModel?.IsDirty != true)
            return;

        e.Cancel = true;

        bool confirmed = false;

        await ExecuteFileOperationAsync(async () =>
        {
            confirmed =
                await ConfirmUnsavedChangesAsync();
        });

        if (!confirmed)
            return;

        allowClose = true;

        Close();
    }


    // Выход через главное меню

    private void Exit_Click(
        object? sender,
        RoutedEventArgs e)
    {
        Close();
    }
}