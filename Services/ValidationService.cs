using System.Collections.Generic;
using Teachers_report.Models;

namespace Teachers_report.Services;

public static class ValidationService
{
    // Проверка отдельной строки отчёта

    public static List<string> ValidateRow(ReportRow row)
    {
        var errors = new List<string>();

        // Проверка основных сведений

        if (string.IsNullOrWhiteSpace(row.Subject))
            errors.Add("Не указана дисциплина.");

        if (string.IsNullOrWhiteSpace(row.Group))
            errors.Add("Не указана группа.");

        if (row.Course <= 0)
            errors.Add("Некорректный курс обучения.");

        if (row.StudentCount <= 0)
            errors.Add(
                "Количество студентов должно быть больше нуля.");

        // Проверка количества оценок

        if (row.Grade5 < 0 ||
            row.Grade4 < 0 ||
            row.Grade3 < 0 ||
            row.Grade2 < 0 ||
            row.NotAttestedCount < 0)
        {
            errors.Add(
                "Количество оценок не может быть отрицательным.");
        }

        // Проверка превышения количества студентов

        int accountedCount =
            CalculationService.CalculateAccountedCount(row);

        if (accountedCount > row.StudentCount)
        {
            errors.Add(
                $"Учтено студентов: {accountedCount} " +
                $"при общем количестве {row.StudentCount}."
            );
        }

        return errors;
    }

    // Проверка всего отчёта

    public static List<string> ValidateReport(Report report)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(report.TeacherName))
            errors.Add("Не указано ФИО преподавателя.");

        if (string.IsNullOrWhiteSpace(report.AcademicYear))
            errors.Add("Не указан учебный год.");

        if (report.Semester < 1 || report.Semester > 2)
            errors.Add("Некорректный номер семестра.");

        if (report.Rows.Count == 0)
            errors.Add("В отчёте отсутствуют строки.");

        for (int i = 0; i < report.Rows.Count; i++)
        {
            var rowErrors = ValidateRow(report.Rows[i]);

            foreach (var error in rowErrors)
            {
                errors.Add($"Строка {i + 1}: {error}");
            }
        }

        return errors;
    }

    // Проверка готовности строки

    public static bool IsRowValid(ReportRow row)
    {
        return ValidateRow(row).Count == 0;
    }

    // Проверка готовности отчёта

    public static bool IsReportValid(Report report)
    {
        return ValidateReport(report).Count == 0;
    }
}