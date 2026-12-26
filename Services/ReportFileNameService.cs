using System.Linq;
using Teachers_report.Models;

namespace Teachers_report.Services;

public static class ReportFileNameService
{
    // Недопустимые символы в Windows и Linux

    private const string InvalidCharacters = "<>:\"/\\|?*";

    // Формирование имени файла

    public static string Generate(
        Report report,
        string extension)
    {
        string teacherName =
            string.IsNullOrWhiteSpace(report.TeacherName)
                ? "Отчёт преподавателя"
                : report.TeacherName.Trim();

        string academicYear =
            string.IsNullOrWhiteSpace(report.AcademicYear)
                ? "Учебный год не указан"
                : report.AcademicYear.Trim();

        string fileName =
            $"{teacherName} — {academicYear} — {report.Semester} семестр";

        fileName = Sanitize(fileName);

        extension = extension.TrimStart('.');

        return $"{fileName}.{extension}";
    }

    // Очистка имени файла

    private static string Sanitize(string fileName)
    {
        return new string(
            fileName.Select(character =>
                InvalidCharacters.Contains(character) ||
                char.IsControl(character)
                    ? '-'
                    : character
            ).ToArray()
        ).Trim().TrimEnd('.');
    }
}