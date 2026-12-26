using System.Linq;
using Teachers_report.Models;

namespace Teachers_report.Services;

public static class CalculationService
{
    // Расчёт процентного значения
    public static double CalculatePercentage(int count, int total)
    {
        if (total <= 0)
            return 0;

        return (double)count / total * 100;
    }

    // Количество аттестованных студентов
    public static int CalculateAttestedCount(ReportRow row)
    {
        return row.Grade5 +
               row.Grade4 +
               row.Grade3 +
               row.Grade2;
    }

    // Общее количество учтённых студентов
    public static int CalculateAccountedCount(ReportRow row)
    {
        return CalculateAttestedCount(row) +
               row.NotAttestedCount;
    }

    // Успеваемость
    public static double CalculatePerformance(ReportRow row)
    {
        int count = row.Grade5 +
                    row.Grade4 +
                    row.Grade3;

        return CalculatePercentage(count, row.StudentCount);
    }

    // Качество знаний
    public static double CalculateQuality(ReportRow row)
    {
        int count = row.Grade5 + row.Grade4;

        return CalculatePercentage(count, row.StudentCount);
    }

    // Средний балл
    public static double CalculateAverageGrade(ReportRow row)
    {
        if (row.StudentCount <= 0)
            return 0;

        double sum = row.Grade5 * 5.0 +
                     row.Grade4 * 4.0 +
                     row.Grade3 * 3.0 +
                     row.Grade2 * 2.0;

        return sum / row.StudentCount;
    }

    // Расчёт итоговых показателей отчёта
    public static ReportSummary CalculateSummary(Report report)
    {
        var rows = report.Rows;

        // Если отчёт пустой
        if (rows.Count == 0)
            return new ReportSummary();

        return new ReportSummary
        {
            StudentCount = rows.Sum(row => row.StudentCount),

            Grade5 = rows.Sum(row => row.Grade5),
            Grade4 = rows.Sum(row => row.Grade4),
            Grade3 = rows.Sum(row => row.Grade3),
            Grade2 = rows.Sum(row => row.Grade2),

            NotAttestedCount = rows.Sum(
                row => row.NotAttestedCount),

            Performance = rows.Average(
                row => CalculatePerformance(row)),

            Quality = rows.Average(
                row => CalculateQuality(row)),

            AverageGrade = rows.Average(
                row => CalculateAverageGrade(row))
        };
    }
}