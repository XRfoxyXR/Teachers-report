using System.Collections.Generic;

namespace Teachers_report.Models;

public class Report
{
    // ФИО преподавателя
    public string TeacherName { get; set; } = string.Empty;

    // Учебный год
    public string AcademicYear { get; set; } = string.Empty;

    // Семестр
    public int Semester { get; set; } = 1;

    // Строки отчёта
    public List<ReportRow> Rows { get; set; } = new();
}