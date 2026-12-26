using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Teachers_report.Models;

namespace Teachers_report.Services;

public static class ProjectService
{
    // Настройки JSON

    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        Encoder = System.Text.Encodings.Web
            .JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    // Сохранение отчёта

    public static async Task SaveAsync(
        Stream stream,
        Report report)
    {
        await JsonSerializer.SerializeAsync(
            stream,
            report,
            Options
        );
    }

    // Загрузка отчёта

    public static async Task<Report> LoadAsync(
        Stream stream)
    {
        var report = await JsonSerializer
            .DeserializeAsync<Report>(stream, Options);

        if (report is null)
        {
            throw new InvalidDataException(
                "Не удалось загрузить отчёт."
            );
        }

        if (report.Rows is null)
        {
            throw new InvalidDataException(
                "В файле отсутствует коллекция строк."
            );
        }

        foreach (var row in report.Rows)
        {
            if (row is null)
            {
                throw new InvalidDataException(
                    "Файл содержит повреждённую строку."
                );
            }
        }

        return report;
    }
}