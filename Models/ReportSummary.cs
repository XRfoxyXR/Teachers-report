namespace Teachers_report.Models;

public class ReportSummary
{
    // Общее количество студентов
    public int StudentCount { get; set; }

    // Общее количество оценок
    public int Grade5 { get; set; }
    public int Grade4 { get; set; }
    public int Grade3 { get; set; }
    public int Grade2 { get; set; }

    // Общее количество неаттестованных
    public int NotAttestedCount { get; set; }

    // Итоговая успеваемость
    public double Performance { get; set; }

    // Итоговое качество знаний
    public double Quality { get; set; }

    // Итоговый средний балл
    public double AverageGrade { get; set; }
}