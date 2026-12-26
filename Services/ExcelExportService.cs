using System.IO;
using ClosedXML.Excel;
using Teachers_report.Models;

namespace Teachers_report.Services;

public static class ExcelExportService
{
    // Первая строка с данными

    private const int FirstDataRow = 6;

    // Экспорт отчёта

    public static void Export(
        Stream stream,
        Report report)
    {
        using var workbook = new XLWorkbook();

        var sheet = workbook.Worksheets.Add("Отчёт");

        ConfigureColumns(sheet);

        CreateTitle(sheet, report);

        CreateHeader(sheet);

        int currentRow = FirstDataRow;

        // Заполнение строк отчёта

        foreach (var row in report.Rows)
        {
            WriteReportRow(
                sheet,
                row,
                currentRow,
                currentRow - FirstDataRow + 1
            );

            currentRow++;
        }

        // Формирование итоговых показателей

        int totalRow = currentRow;

        CreateTotalRow(sheet, totalRow);

        CreateSummary(sheet, totalRow);

        // Оформление

        ApplyStyles(sheet, totalRow);

        ConfigurePrinting(sheet, totalRow);

        // Сохранение документа

        workbook.SaveAs(stream, new SaveOptions
        {
            EvaluateFormulasBeforeSaving = true
        });
    }

    // Настройка ширины столбцов

    private static void ConfigureColumns(
        IXLWorksheet sheet)
    {
        double[] widths =
        {
            5,      // A — номер
            32,     // B — дисциплина
            12,     // C — группа
            8,      // D — курс
            11,     // E — студенты
            8,      // F — пятёрки
            8,      // G — процент пятёрок
            8,      // H — четвёрки
            8,      // I — процент четвёрок
            12,     // J — качество
            8,      // K — тройки
            8,      // L — процент троек
            8,      // M — двойки
            8,      // N — процент двоек
            25,     // O — неуспевающие
            25,     // P — неаттестованные
            10      // Q — средний балл
        };

        for (int i = 0; i < widths.Length; i++)
        {
            sheet.Column(i + 1).Width = widths[i];
        }
    }

    // Заголовок отчёта

    private static void CreateTitle(
        IXLWorksheet sheet,
        Report report)
    {
        string semester = report.Semester == 2
            ? "II"
            : "I";

        sheet.Range("A2:Q2").Merge();

        sheet.Cell("A2").Value =
            $"ОТЧЕТ ПРЕПОДАВАТЕЛЯ {report.TeacherName}";

        sheet.Range("A3:Q3").Merge();

        sheet.Cell("A3").Value =
            $"ПО ИТОГАМ УСПЕВАЕМОСТИ ЗА {semester} " +
            $"СЕМЕСТР {report.AcademicYear} УЧ. ГОДА";

        sheet.Row(2).Height = 22;
        sheet.Row(3).Height = 22;
    }

    // Заголовки таблицы

    private static void CreateHeader(
        IXLWorksheet sheet)
    {
        sheet.Cell("A4").Value = "№";
        sheet.Cell("A5").Value = "п/п";

        sheet.Range("B4:B5").Merge();
        sheet.Cell("B4").Value =
            "Наименование дисциплины";

        sheet.Range("C4:C5").Merge();
        sheet.Cell("C4").Value = "Группа";

        sheet.Range("D4:D5").Merge();
        sheet.Cell("D4").Value = "Курс";

        sheet.Cell("E4").Value = "Кол.";
        sheet.Cell("E5").Value = "студентов";

        // Отлично

        sheet.Range("F4:G4").Merge();
        sheet.Cell("F4").Value = "«Отлично»";

        sheet.Cell("F5").Value = "кол.";
        sheet.Cell("G5").Value = "%";

        // Хорошо

        sheet.Range("H4:I4").Merge();
        sheet.Cell("H4").Value = "«Хорошо»";

        sheet.Cell("H5").Value = "кол.";
        sheet.Cell("I5").Value = "%";

        // Качество знаний

        sheet.Range("J4:J5").Merge();
        sheet.Cell("J4").Value = "Качество";

        // Удовлетворительно

        sheet.Range("K4:L4").Merge();
        sheet.Cell("K4").Value = "«Удовл»";

        sheet.Cell("K5").Value = "кол.";
        sheet.Cell("L5").Value = "%";

        // Неудовлетворительно

        sheet.Range("M4:N4").Merge();
        sheet.Cell("M4").Value = "«Неудовл»";

        sheet.Cell("M5").Value = "кол.";
        sheet.Cell("N5").Value = "%";

        // Списки студентов

        sheet.Range("O4:O5").Merge();

        sheet.Cell("O4").Value =
            "ФИО неуспевающих (неудовлетворительно)";

        sheet.Range("P4:P5").Merge();

        sheet.Cell("P4").Value =
            "ФИО неаттестованных (н/а)";

        // Средний балл

        sheet.Cell("Q4").Value = "Ср.";
        sheet.Cell("Q5").Value = "балл";

        sheet.Row(4).Height = 32;
        sheet.Row(5).Height = 32;
    }

    // Заполнение строки отчёта

    private static void WriteReportRow(
        IXLWorksheet sheet,
        ReportRow row,
        int rowNumber,
        int index)
    {
        int r = rowNumber;

        // Основные сведения

        sheet.Cell(r, 1).Value = index;

        sheet.Cell(r, 2).Value =
            row.Subject ?? string.Empty;

        sheet.Cell(r, 3).Value =
            row.Group ?? string.Empty;

        sheet.Cell(r, 4).Value = row.Course;

        sheet.Cell(r, 5).Value = row.StudentCount;

        // Отлично

        sheet.Cell(r, 6).Value = row.Grade5;

        sheet.Cell(r, 7).FormulaA1 =
            $"IF(E{r}=0,0,F{r}/E{r})";

        // Хорошо

        sheet.Cell(r, 8).Value = row.Grade4;

        sheet.Cell(r, 9).FormulaA1 =
            $"IF(E{r}=0,0,H{r}/E{r})";

        // Качество знаний

        sheet.Cell(r, 10).FormulaA1 =
            $"G{r}+I{r}";

        // Удовлетворительно

        sheet.Cell(r, 11).Value = row.Grade3;

        sheet.Cell(r, 12).FormulaA1 =
            $"IF(E{r}=0,0,K{r}/E{r})";

        // Неудовлетворительно

        sheet.Cell(r, 13).Value = row.Grade2;

        sheet.Cell(r, 14).FormulaA1 =
            $"IF(E{r}=0,0,M{r}/E{r})";

        // Неуспевающие

        sheet.Cell(r, 15).Value =
            row.FailedStudents ?? string.Empty;

        // Неаттестованные

        sheet.Cell(r, 16).Value =
            row.NotAttestedStudents ?? string.Empty;

        // Средний балл

        sheet.Cell(r, 17).FormulaA1 =
            $"IF(E{r}=0,0," +
            $"(F{r}*5+H{r}*4+K{r}*3+M{r}*2)/E{r})";
    }

    // Строка ИТОГО

    private static void CreateTotalRow(
        IXLWorksheet sheet,
        int totalRow)
    {
        sheet.Cell(totalRow, 2).Value = "ИТОГО:";

        int lastDataRow = totalRow - 1;

        string[] percentageColumns =
        {
            "G",
            "I",
            "J",
            "L",
            "N"
        };

        foreach (string column in percentageColumns)
        {
            var cell = sheet.Cell(
                $"{column}{totalRow}");

            if (lastDataRow < FirstDataRow)
            {
                cell.Value = 0;
            }
            else
            {
                cell.FormulaA1 =
                    $"AVERAGE({column}{FirstDataRow}:" +
                    $"{column}{lastDataRow})";
            }
        }

        sheet.Row(totalRow).Height = 25;
    }

    // Общая успеваемость и качество

    private static void CreateSummary(
        IXLWorksheet sheet,
        int totalRow)
    {
        int performanceRow = totalRow + 2;
        int qualityRow = totalRow + 3;

        // Успеваемость

        sheet.Cell($"J{performanceRow}").Value =
            "успеваемость";

        sheet.Cell($"K{performanceRow}").FormulaA1 =
            $"J{totalRow}+L{totalRow}";

        // Качество знаний

        sheet.Cell($"J{qualityRow}").Value =
            "качество";

        sheet.Cell($"K{qualityRow}").FormulaA1 =
            $"J{totalRow}";

        // Формат процентов

        sheet.Cell($"K{performanceRow}")
            .Style.NumberFormat.Format = "0%";

        sheet.Cell($"K{qualityRow}")
            .Style.NumberFormat.Format = "0%";

        sheet.Row(performanceRow).Height = 22;
        sheet.Row(qualityRow).Height = 22;
    }

    // Оформление отчёта

    private static void ApplyStyles(
        IXLWorksheet sheet,
        int totalRow)
    {
        // Основная таблица

        var table = sheet.Range(
            $"A4:Q{totalRow}");

        table.Style.Font.FontName =
            "Times New Roman";

        table.Style.Font.FontSize = 12;

        table.Style.Font.Bold = true;

        table.Style.Alignment.Horizontal =
            XLAlignmentHorizontalValues.Center;

        table.Style.Alignment.Vertical =
            XLAlignmentVerticalValues.Center;

        table.Style.Alignment.WrapText = true;

        // Границы таблицы

        table.Style.Border.OutsideBorder =
            XLBorderStyleValues.Thin;

        table.Style.Border.InsideBorder =
            XLBorderStyleValues.Thin;

        // Заголовок документа

        var title = sheet.Range("A2:Q3");

        title.Style.Font.FontName =
            "Times New Roman";

        title.Style.Font.FontSize = 14;

        title.Style.Font.Bold = true;

        title.Style.Alignment.Horizontal =
            XLAlignmentHorizontalValues.Center;

        title.Style.Alignment.Vertical =
            XLAlignmentVerticalValues.Center;

        // Формат процентов

        string[] percentageColumns =
        {
            "G",
            "I",
            "J",
            "L",
            "N"
        };

        foreach (string column in percentageColumns)
        {
            sheet.Range(
                $"{column}{FirstDataRow}:" +
                $"{column}{totalRow}")
                .Style.NumberFormat.Format = "0%";
        }

        // Формат среднего балла

        if (totalRow > FirstDataRow)
        {
            sheet.Range(
                $"Q{FirstDataRow}:Q{totalRow - 1}")
                .Style.NumberFormat.Format = "0.00";

            // Автоматическая высота строк

            sheet.Rows(
                FirstDataRow,
                totalRow - 1)
                .AdjustToContents();

            // Минимальная высота строк

            for (int r = FirstDataRow; r < totalRow; r++)
            {
                if (sheet.Row(r).Height < 24)
                {
                    sheet.Row(r).Height = 24;
                }
            }
        }

        // Итоговые показатели

        var summary = sheet.Range(
            $"J{totalRow + 2}:K{totalRow + 3}");

        summary.Style.Font.FontName =
            "Calibri";

        summary.Style.Font.FontSize = 11;
    }

    // Настройка печати

    private static void ConfigurePrinting(
        IXLWorksheet sheet,
        int totalRow)
    {
        sheet.PageSetup.PageOrientation =
            XLPageOrientation.Landscape;

        sheet.PageSetup.PaperSize =
            XLPaperSize.A4Paper;

        sheet.PageSetup.PagesWide = 1;

        sheet.PageSetup.PagesTall = 0;

        sheet.PageSetup.CenterHorizontally = true;

        sheet.PageSetup.PrintAreas.Add(
            $"A2:Q{totalRow + 3}");

        // Повторение заголовков на каждой странице

        sheet.PageSetup.SetRowsToRepeatAtTop(4, 5);
    }
}