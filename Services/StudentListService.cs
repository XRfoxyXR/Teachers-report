using System;

namespace Teachers_report.Services;

public static class StudentListService
{
    // Получение массива фамилий студентов
    public static string[] ParseStudents(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return Array.Empty<string>();

        return text.Split(
            new[] { '\n', '\r', ',', ';' },
            StringSplitOptions.RemoveEmptyEntries |
            StringSplitOptions.TrimEntries
        );
    }

    // Подсчёт количества студентов
    public static int CountStudents(string? text)
    {
        return ParseStudents(text).Length;
    }
}