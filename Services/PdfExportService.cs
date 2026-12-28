using System;
using System.Globalization;
using System.IO;
using System.Linq;
using QuestPDF.Drawing;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Teachers_report.Models;

namespace Teachers_report.Services;

public static class PdfExportService
{
    private const string FontName = "Liberation Serif";

    private static readonly CultureInfo Culture =
        CultureInfo.GetCultureInfo("ru-RU");

    private static readonly object ExportLock = new();

    private static bool isInitialized;

    // Экспорт отчёта

    public static void Export(
        Stream stream,
        Report report)
    {
        lock (ExportLock)
        {
            Initialize();

            Document.Create(document =>
            {
                document.Page(page =>
                {
                    // Настройки страницы

                    page.Size(PageSizes.A4.Landscape());

                    page.Margin(1, Unit.Centimetre);

                    page.PageColor(Colors.White);

                    page.DefaultTextStyle(style => style
                        .FontFamily(FontName)
                        .FontSize(8)
                        .Bold());

                    // Содержимое отчёта

                    page.Content().Column(column =>
                    {
                        column.Spacing(8);

                        column.Item().Element(container =>
                            CreateTitle(container, report));

                        column.Item().Element(container =>
                            CreateTable(container, report));

                        column.Item().Element(container =>
                            CreateSummary(container, report));
                    });
                });
            })
            .GeneratePdf(stream);
        }
    }

    // Инициализация QuestPDF

    private static void Initialize()
    {
        if (isInitialized)
            return;

        QuestPDF.Settings.License =
            LicenseType.Community;

        QuestPDF.Settings.UseSystemFonts = false;

        QuestPDF.Settings.ThrowOnMissingFontFamilies = false;

        QuestPDF.Settings.ThrowOnMissingTextGlyphs = true;

        RegisterFont("LiberationSerif-Regular.ttf");
        RegisterFont("LiberationSerif-Bold.ttf");
        RegisterFont("LiberationSerif-Italic.ttf");
        RegisterFont("LiberationSerif-BoldItalic.ttf");

        isInitialized = true;
    }

    // Регистрация встроенного шрифта

    private static void RegisterFont(string fileName)
    {
        var assembly = typeof(PdfExportService).Assembly;

        string? resourceName = assembly
            .GetManifestResourceNames()
            .FirstOrDefault(name =>
                name.EndsWith(
                    $".Fonts.{fileName}",
                    StringComparison.Ordinal));

        if (resourceName is null)
        {
            throw new FileNotFoundException(
                $"Встроенный шрифт {fileName} не найден.");
        }

        using var stream =
            assembly.GetManifestResourceStream(resourceName)
            ?? throw new FileNotFoundException(resourceName);

        FontManager.RegisterFontFromStream(stream);
    }

    // Заголовок отчёта

    private static void CreateTitle(
        IContainer container,
        Report report)
    {
        string semester = report.Semester == 2
            ? "II"
            : "I";

        container.Column(column =>
        {
            column.Spacing(4);

            column.Item()
                .AlignCenter()
                .Text(
                    $"ОТЧЕТ ПРЕПОДАВАТЕЛЯ {report.TeacherName}")
                .FontSize(13)
                .Bold();

            column.Item()
                .AlignCenter()
                .Text(
                    $"ПО ИТОГАМ УСПЕВАЕМОСТИ ЗА {semester} " +
                    $"СЕМЕСТР {report.AcademicYear} УЧ. ГОДА")
                .FontSize(12)
                .Bold();
        });
    }

    // Создание таблицы

    private static void CreateTable(
        IContainer container,
        Report report)
    {
        container.Table(table =>
        {
            // Относительная ширина столбцов

            table.ColumnsDefinition(columns =>
            {
                columns.RelativeColumn(0.7f); // A
                columns.RelativeColumn(4.0f); // B
                columns.RelativeColumn(1.5f); // C
                columns.RelativeColumn(0.9f); // D
                columns.RelativeColumn(1.8f); // E

                columns.RelativeColumn(1.0f); // F
                columns.RelativeColumn(1.0f); // G

                columns.RelativeColumn(1.0f); // H
                columns.RelativeColumn(1.0f); // I

                columns.RelativeColumn(1.4f); // J

                columns.RelativeColumn(1.0f); // K
                columns.RelativeColumn(1.0f); // L

                columns.RelativeColumn(1.0f); // M
                columns.RelativeColumn(1.0f); // N

                columns.RelativeColumn(3.8f); // O
                columns.RelativeColumn(3.8f); // P

                columns.RelativeColumn(1.3f); // Q
            });

            // Повторяемые заголовки таблицы

            table.Header(header =>
            {
                // Первая строка

                header.Cell()
                    .Row(1).Column(1).RowSpan(2)
                    .Element(HeaderCell)
                    .Text("№\nп/п");

                header.Cell()
                    .Row(1).Column(2).RowSpan(2)
                    .Element(HeaderCell)
                    .Text("Наименование дисциплины");

                header.Cell()
                    .Row(1).Column(3).RowSpan(2)
                    .Element(HeaderCell)
                    .Text("Группа");

                header.Cell()
                    .Row(1).Column(4).RowSpan(2)
                    .Element(HeaderCell)
                    .Text("Курс");

                header.Cell()
                    .Row(1).Column(5).RowSpan(2)
                    .Element(HeaderCell)
                    .Text("Кол.\nстудентов");

                header.Cell()
                    .Row(1).Column(6).ColumnSpan(2)
                    .Element(HeaderCell)
                    .Text("«Отлично»");

                header.Cell()
                    .Row(1).Column(8).ColumnSpan(2)
                    .Element(HeaderCell)
                    .Text("«Хорошо»");

                header.Cell()
                    .Row(1).Column(10).RowSpan(2)
                    .Element(HeaderCell)
                    .Text("Качество");

                header.Cell()
                    .Row(1).Column(11).ColumnSpan(2)
                    .Element(HeaderCell)
                    .Text("«Удовл»");

                header.Cell()
                    .Row(1).Column(13).ColumnSpan(2)
                    .Element(HeaderCell)
                    .Text("«Неудовл»");

                header.Cell()
                    .Row(1).Column(15).RowSpan(2)
                    .Element(HeaderCell)
                    .Text("ФИО неуспевающих (неудовлетворительно)");

                header.Cell()
                    .Row(1).Column(16).RowSpan(2)
                    .Element(HeaderCell)
                    .Text("ФИО неаттестованных (н/а)");

                header.Cell()
                    .Row(1).Column(17).RowSpan(2)
                    .Element(HeaderCell)
                    .Text("Ср.\nбалл");

                // Вторая строка

                header.Cell()
                    .Row(2).Column(6)
                    .Element(HeaderCell)
                    .Text("кол.");

                header.Cell()
                    .Row(2).Column(7)
                    .Element(HeaderCell)
                    .Text("%");

                header.Cell()
                    .Row(2).Column(8)
                    .Element(HeaderCell)
                    .Text("кол.");

                header.Cell()
                    .Row(2).Column(9)
                    .Element(HeaderCell)
                    .Text("%");

                header.Cell()
                    .Row(2).Column(11)
                    .Element(HeaderCell)
                    .Text("кол.");

                header.Cell()
                    .Row(2).Column(12)
                    .Element(HeaderCell)
                    .Text("%");

                header.Cell()
                    .Row(2).Column(13)
                    .Element(HeaderCell)
                    .Text("кол.");

                header.Cell()
                    .Row(2).Column(14)
                    .Element(HeaderCell)
                    .Text("%");
            });

            // Заполнение строк

            int index = 1;

            foreach (var row in report.Rows)
            {
                WriteReportRow(table, row, index);

                index++;
            }

            // Итоговая строка

            CreateTotalRow(table, report);
        });
    }

    // Заполнение строки отчёта

    private static void WriteReportRow(
        TableDescriptor table,
        ReportRow row,
        int index)
    {
        // Основные сведения

        table.Cell().Element(DataCell)
            .Text(index.ToString());

        table.Cell().Element(DataCell)
            .Text(row.Subject ?? string.Empty);

        table.Cell().Element(DataCell)
            .Text(row.Group ?? string.Empty);

        table.Cell().Element(DataCell)
            .Text(row.Course.ToString());

        table.Cell().Element(DataCell)
            .Text(row.StudentCount.ToString());

        // Отлично

        table.Cell().Element(DataCell)
            .Text(row.Grade5.ToString());

        table.Cell().Element(DataCell)
            .Text(FormatPercentage(
                CalculationService.CalculatePercentage(
                    row.Grade5,
                    row.StudentCount)));

        // Хорошо

        table.Cell().Element(DataCell)
            .Text(row.Grade4.ToString());

        table.Cell().Element(DataCell)
            .Text(FormatPercentage(
                CalculationService.CalculatePercentage(
                    row.Grade4,
                    row.StudentCount)));

        // Качество знаний

        table.Cell().Element(DataCell)
            .Text(FormatPercentage(
                CalculationService.CalculateQuality(row)));

        // Удовлетворительно

        table.Cell().Element(DataCell)
            .Text(row.Grade3.ToString());

        table.Cell().Element(DataCell)
            .Text(FormatPercentage(
                CalculationService.CalculatePercentage(
                    row.Grade3,
                    row.StudentCount)));

        // Неудовлетворительно

        table.Cell().Element(DataCell)
            .Text(row.Grade2.ToString());

        table.Cell().Element(DataCell)
            .Text(FormatPercentage(
                CalculationService.CalculatePercentage(
                    row.Grade2,
                    row.StudentCount)));

        // Списки студентов

        table.Cell().Element(DataCell)
            .Text(row.FailedStudents ?? string.Empty);

        table.Cell().Element(DataCell)
            .Text(row.NotAttestedStudents ?? string.Empty);

        // Средний балл

        table.Cell().Element(DataCell)
            .Text(
                CalculationService
                    .CalculateAverageGrade(row)
                    .ToString("F2", Culture));
    }

    // Итоговая строка

    private static void CreateTotalRow(
        TableDescriptor table,
        Report report)
    {
        double grade5Percentage = 0;
        double grade4Percentage = 0;
        double grade3Percentage = 0;
        double grade2Percentage = 0;
        double quality = 0;

        int count = report.Rows.Count;

        foreach (var row in report.Rows)
        {
            grade5Percentage +=
                CalculationService.CalculatePercentage(
                    row.Grade5,
                    row.StudentCount);

            grade4Percentage +=
                CalculationService.CalculatePercentage(
                    row.Grade4,
                    row.StudentCount);

            grade3Percentage +=
                CalculationService.CalculatePercentage(
                    row.Grade3,
                    row.StudentCount);

            grade2Percentage +=
                CalculationService.CalculatePercentage(
                    row.Grade2,
                    row.StudentCount);

            quality +=
                CalculationService.CalculateQuality(row);
        }

        if (count > 0)
        {
            grade5Percentage /= count;
            grade4Percentage /= count;
            grade3Percentage /= count;
            grade2Percentage /= count;
            quality /= count;
        }

        // A — E

        table.Cell().Element(TotalCell)
            .Text(string.Empty);

        table.Cell().Element(TotalCell)
            .Text("ИТОГО:");

        table.Cell().Element(TotalCell)
            .Text(string.Empty);

        table.Cell().Element(TotalCell)
            .Text(string.Empty);

        table.Cell().Element(TotalCell)
            .Text(string.Empty);

        // F — G

        table.Cell().Element(TotalCell)
            .Text(string.Empty);

        table.Cell().Element(TotalCell)
            .Text(FormatPercentage(grade5Percentage));

        // H — I

        table.Cell().Element(TotalCell)
            .Text(string.Empty);

        table.Cell().Element(TotalCell)
            .Text(FormatPercentage(grade4Percentage));

        // J

        table.Cell().Element(TotalCell)
            .Text(FormatPercentage(quality));

        // K — L

        table.Cell().Element(TotalCell)
            .Text(string.Empty);

        table.Cell().Element(TotalCell)
            .Text(FormatPercentage(grade3Percentage));

        // M — N

        table.Cell().Element(TotalCell)
            .Text(string.Empty);

        table.Cell().Element(TotalCell)
            .Text(FormatPercentage(grade2Percentage));

        // O — Q

        table.Cell().Element(TotalCell)
            .Text(string.Empty);

        table.Cell().Element(TotalCell)
            .Text(string.Empty);

        table.Cell().Element(TotalCell)
            .Text(string.Empty);
    }

    // Итоговые показатели

    private static void CreateSummary(
        IContainer container,
        Report report)
    {
        var summary =
            CalculationService.CalculateSummary(report);

        container
            .ShowEntire()
            .AlignRight()
            .Column(column =>
            {
                column.Spacing(4);

                column.Item()
                    .AlignRight()
                    .Text(
                        $"Успеваемость: " +
                        $"{FormatPercentage(summary.Performance)}")
                    .FontSize(11)
                    .Bold();

                column.Item()
                    .AlignRight()
                    .Text(
                        $"Качество знаний: " +
                        $"{FormatPercentage(summary.Quality)}")
                    .FontSize(11)
                    .Bold();
            });
    }

    // Стиль заголовков

    private static IContainer HeaderCell(
        IContainer container)
    {
        return container
            .Border(0.5f)
            .BorderColor(Colors.Black)
            .MinHeight(20)
            .PaddingVertical(4)
            .PaddingHorizontal(2)
            .AlignCenter()
            .AlignMiddle();
    }

    // Стиль обычных ячеек

    private static IContainer DataCell(
        IContainer container)
    {
        return container
            .Border(0.5f)
            .BorderColor(Colors.Black)
            .MinHeight(20)
            .PaddingVertical(3)
            .PaddingHorizontal(2)
            .AlignCenter()
            .AlignMiddle();
    }

    // Стиль итоговых ячеек

    private static IContainer TotalCell(
        IContainer container)
    {
        return container
            .Border(0.5f)
            .BorderColor(Colors.Black)
            .MinHeight(22)
            .PaddingVertical(4)
            .PaddingHorizontal(2)
            .AlignCenter()
            .AlignMiddle();
    }

    // Форматирование процентов

    private static string FormatPercentage(double value)
    {
        return value.ToString("F0", Culture) + "%";
    }
}