using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using Teachers_report.Models;
using Teachers_report.Services;

namespace Teachers_report.ViewModels;

public partial class ReportRowViewModel : ViewModelBase
{
    // Основные сведения

    [ObservableProperty]
    private string subject = string.Empty;

    [ObservableProperty]
    private string group = string.Empty;

    [ObservableProperty]
    private int course = 1;

    [ObservableProperty]
    private int studentCount;

    // Количество оценок

    [ObservableProperty]
    private int grade5;

    [ObservableProperty]
    private int grade4;

    [ObservableProperty]
    private int grade3;

    [ObservableProperty]
    private int grade2;

    [ObservableProperty]
    private int notAttestedCount;

    // Списки студентов

    [ObservableProperty]
    private string failedStudents = string.Empty;

    [ObservableProperty]
    private string notAttestedStudents = string.Empty;

    // Процентное соотношение оценок

    public double Grade5Percentage =>
        CalculationService.CalculatePercentage(
            Grade5, StudentCount);

    public double Grade4Percentage =>
        CalculationService.CalculatePercentage(
            Grade4, StudentCount);

    public double Grade3Percentage =>
        CalculationService.CalculatePercentage(
            Grade3, StudentCount);

    public double Grade2Percentage =>
        CalculationService.CalculatePercentage(
            Grade2, StudentCount);

    public double NotAttestedPercentage =>
        CalculationService.CalculatePercentage(
            NotAttestedCount, StudentCount);

    // Вычисляемые показатели

    public double Performance =>
        CalculationService.CalculatePerformance(ToModel());

    public double Quality =>
        CalculationService.CalculateQuality(ToModel());

    public double AverageGrade =>
        CalculationService.CalculateAverageGrade(ToModel());

    public int AttestedCount =>
        CalculationService.CalculateAttestedCount(ToModel());

    public int AccountedCount =>
        CalculationService.CalculateAccountedCount(ToModel());

    // Предупреждения

    public int RemainingCount =>
        StudentCount - AccountedCount;

    public bool HasWarning =>
        RemainingCount > 0;

    public string WarningMessage =>
        HasWarning
            ? $"Не учтено студентов: {RemainingCount}."
            : string.Empty;

    // Валидация

    public List<string> Errors =>
        ValidationService.ValidateRow(ToModel());

    public bool IsValid =>
        ValidationService.IsRowValid(ToModel());

    public string ValidationMessage =>
        string.Join("\n", Errors);

    // Преобразование ViewModel в модель

    public ReportRow ToModel()
    {
        return new ReportRow
        {
            Subject = Subject,
            Group = Group,
            Course = Course,
            StudentCount = StudentCount,

            Grade5 = Grade5,
            Grade4 = Grade4,
            Grade3 = Grade3,
            Grade2 = Grade2,

            NotAttestedCount = NotAttestedCount,

            FailedStudents = FailedStudents,
            NotAttestedStudents = NotAttestedStudents
        };
    }

    // Создание ViewModel из модели

    public static ReportRowViewModel FromModel(ReportRow row)
    {
        return new ReportRowViewModel
        {
            Subject = row.Subject ?? string.Empty,
            Group = row.Group ?? string.Empty,
            Course = row.Course,
            StudentCount = row.StudentCount,

            Grade5 = row.Grade5,
            Grade4 = row.Grade4,
            Grade3 = row.Grade3,
            Grade2 = row.Grade2,

            NotAttestedCount = row.NotAttestedCount,

            FailedStudents =
                row.FailedStudents ?? string.Empty,

            NotAttestedStudents =
                row.NotAttestedStudents ?? string.Empty
        };
    }

    // Обновление вычисляемых свойств

    private void RefreshCalculatedProperties()
    {
        OnPropertyChanged(nameof(Grade5Percentage));
        OnPropertyChanged(nameof(Grade4Percentage));
        OnPropertyChanged(nameof(Grade3Percentage));
        OnPropertyChanged(nameof(Grade2Percentage));
        OnPropertyChanged(nameof(NotAttestedPercentage));

        OnPropertyChanged(nameof(Performance));
        OnPropertyChanged(nameof(Quality));
        OnPropertyChanged(nameof(AverageGrade));

        OnPropertyChanged(nameof(AttestedCount));
        OnPropertyChanged(nameof(AccountedCount));

        OnPropertyChanged(nameof(RemainingCount));
        OnPropertyChanged(nameof(HasWarning));
        OnPropertyChanged(nameof(WarningMessage));

        RefreshValidation();
    }

    // Обновление результатов валидации

    private void RefreshValidation()
    {
        OnPropertyChanged(nameof(Errors));
        OnPropertyChanged(nameof(IsValid));
        OnPropertyChanged(nameof(ValidationMessage));
    }

    // Реакция на изменение основных сведений

    partial void OnSubjectChanged(string value)
        => RefreshValidation();

    partial void OnGroupChanged(string value)
        => RefreshValidation();

    partial void OnCourseChanged(int value)
        => RefreshValidation();

    // Реакция на изменение числовых значений

    partial void OnStudentCountChanged(int value)
        => RefreshCalculatedProperties();

    partial void OnGrade5Changed(int value)
        => RefreshCalculatedProperties();

    partial void OnGrade4Changed(int value)
        => RefreshCalculatedProperties();

    partial void OnGrade3Changed(int value)
        => RefreshCalculatedProperties();

    partial void OnGrade2Changed(int value)
        => RefreshCalculatedProperties();

    partial void OnNotAttestedCountChanged(int value)
        => RefreshCalculatedProperties();
}