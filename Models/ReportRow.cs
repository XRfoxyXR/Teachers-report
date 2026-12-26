namespace Teachers_report.Models;

public class ReportRow
{
    // Наименование дисциплины
    public string Subject { get; set; } = string.Empty;

    // Наименование группы
    public string Group { get; set; } = string.Empty;

    // Курс обучения
    public int Course { get; set; } = 1;

    // Общее количество студентов
    public int StudentCount { get; set; }

    // Количество оценок
    public int Grade5 { get; set; }
    public int Grade4 { get; set; }
    public int Grade3 { get; set; }
    public int Grade2 { get; set; }

    // Количество неаттестованных
    public int NotAttestedCount { get; set; }

    // Фамилии неуспевающих
    public string FailedStudents { get; set; } = string.Empty;

    // Фамилии неаттестованных
    public string NotAttestedStudents { get; set; } = string.Empty;
}