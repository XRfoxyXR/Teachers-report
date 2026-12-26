using System;
using System.IO;
using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;
using Teachers_report.Models;

namespace Teachers_report.Services;

public static class SettingsService
{
    private static readonly string SettingsDirectory =
        GetSettingsDirectory();

    private static readonly string SettingsFilePath =
        Path.Combine(SettingsDirectory, "settings.json");

    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,

        PropertyNameCaseInsensitive = true,

        Converters =
        {
            new JsonStringEnumConverter()
        },

        Encoder =
            System.Text.Encodings.Web.JavaScriptEncoder
                .UnsafeRelaxedJsonEscaping
    };

    public static AppSettings Current { get; private set; } =
        new();


    // Определение каталога настроек

    private static string GetSettingsDirectory()
    {
        string baseDirectory;

        if (OperatingSystem.IsLinux())
        {
            baseDirectory =
                Environment.GetEnvironmentVariable(
                    "XDG_CONFIG_HOME") ?? string.Empty;

            if (string.IsNullOrWhiteSpace(baseDirectory) ||
                !Path.IsPathRooted(baseDirectory))
            {
                baseDirectory = Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.UserProfile),
                    ".config");
            }
        }
        else
        {
            baseDirectory = Environment.GetFolderPath(
                Environment.SpecialFolder.ApplicationData);
        }

        return Path.Combine(
            baseDirectory,
            "Teachers-report");
    }


    // Загрузка настроек

    public static void Load()
    {
        try
        {
            if (!File.Exists(SettingsFilePath))
            {
                Current = new AppSettings();

                Save();

                return;
            }

            string json =
                File.ReadAllText(SettingsFilePath);

            Current =
                JsonSerializer.Deserialize<AppSettings>(
                    json,
                    Options)
                ?? new AppSettings();

            if (!Enum.IsDefined(Current.Theme))
            {
                Current.Theme = AppTheme.System;
            }
        }
        catch (Exception exception)
        {
            Debug.WriteLine(
                $"Ошибка загрузки настроек: {exception.Message}");

            Current = new AppSettings();
        }
    }


    // Сохранение настроек

    public static bool Save()
    {
        string temporaryFile =
            SettingsFilePath + ".tmp";

        try
        {
            Directory.CreateDirectory(
                SettingsDirectory);

            string json =
                JsonSerializer.Serialize(
                    Current,
                    Options);

            File.WriteAllText(
                temporaryFile,
                json);

            File.Move(
                temporaryFile,
                SettingsFilePath,
                overwrite: true);

            return true;
        }
        catch (Exception exception)
        {
            Debug.WriteLine(
                $"Ошибка сохранения настроек: {exception.Message}");

            return false;
        }
    }
}