using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Teachers_report.Models;
using Teachers_report.Services;

namespace Teachers_report.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    // Общие сведения об отчёте

    [ObservableProperty]
    private string teacherName = string.Empty;

    [ObservableProperty]
    private string academicYear = string.Empty;

    [ObservableProperty]
    private int semester = 1;

    // Коллекция строк отчёта

    public ObservableCollection<ReportRowViewModel> Rows { get; }
        = new();

    // Выбранная строка

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RemoveRowCommand))]
    private ReportRowViewModel? selectedRow;

    // Итоговые показатели

    [ObservableProperty]
    private ReportSummary summary = new();

    // Ошибки

    [ObservableProperty]
    private List<string> errors = new();

    public bool IsValid => Errors.Count == 0;

    public bool HasErrors => Errors.Count > 0;

    public string ValidationMessage =>
        string.Join("\n", Errors);

    // Предупреждения

    [ObservableProperty]
    private List<string> warnings = new();

    public bool HasWarnings => Warnings.Count > 0;

    public string WarningMessage =>
        string.Join("\n", Warnings);

    // Состояние отчёта

    public bool IsComplete =>
        !HasErrors && !HasWarnings;

    public string StatusMessage
    {
        get
        {
            if (HasErrors)
                return $"Ошибок: {Errors.Count}";

            if (HasWarnings)
                return $"Предупреждений: {Warnings.Count}";

            return "Отчёт заполнен корректно";
        }
    }

    // Несохранённые изменения

    [ObservableProperty]
    private bool isDirty;

    private string savedState = string.Empty;

    // Отслеживание подписок на строки

    private readonly HashSet<ReportRowViewModel> trackedRows
        = new();

    // Блокировка промежуточных расчётов

    private bool isLoading;

    // Конструктор

    public MainWindowViewModel()
    {
        Rows.CollectionChanged += OnRowsChanged;

        CreateNewReport();
    }

    // Создание нового отчёта

    public void CreateNewReport()
    {
        LoadFromModel(new Report
        {
            TeacherName = string.Empty,
            AcademicYear = string.Empty,
            Semester = 1,

            Rows = new List<ReportRow>
            {
                new ReportRow
                {
                    Course = 1
                }
            }
        });

        MarkAsSaved();
    }

    // Добавление строки

    [RelayCommand]
    private void AddRow()
    {
        var row = new ReportRowViewModel();

        Rows.Add(row);

        SelectedRow = row;
    }

    // Проверка возможности удаления строки

    private bool CanRemoveRow()
    {
        return SelectedRow is not null &&
               Rows.Contains(SelectedRow);
    }

    // Удаление выбранной строки

    [RelayCommand(CanExecute = nameof(CanRemoveRow))]
    private void RemoveRow()
    {
        if (SelectedRow is null)
            return;

        int index = Rows.IndexOf(SelectedRow);

        if (index < 0)
            return;

        Rows.RemoveAt(index);

        SelectedRow = Rows.Count > 0
            ? Rows[System.Math.Min(index, Rows.Count - 1)]
            : null;
    }

    // Отслеживание изменений коллекции

    private void OnRowsChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        foreach (var row in trackedRows.ToArray())
        {
            if (!Rows.Contains(row))
            {
                row.PropertyChanged -= OnRowPropertyChanged;

                trackedRows.Remove(row);
            }
        }

        foreach (var row in Rows)
        {
            if (trackedRows.Add(row))
            {
                row.PropertyChanged += OnRowPropertyChanged;
            }
        }

        RemoveRowCommand.NotifyCanExecuteChanged();

        RefreshReport();
    }

    // Отслеживание изменений данных строки

    private void OnRowPropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName is
            nameof(ReportRowViewModel.Subject) or
            nameof(ReportRowViewModel.Group) or
            nameof(ReportRowViewModel.Course) or
            nameof(ReportRowViewModel.StudentCount) or
            nameof(ReportRowViewModel.Grade5) or
            nameof(ReportRowViewModel.Grade4) or
            nameof(ReportRowViewModel.Grade3) or
            nameof(ReportRowViewModel.Grade2) or
            nameof(ReportRowViewModel.NotAttestedCount) or
            nameof(ReportRowViewModel.FailedStudents) or
            nameof(ReportRowViewModel.NotAttestedStudents))
        {
            RefreshReport();
        }
    }

    // Преобразование ViewModel в модель отчёта

    public Report ToModel()
    {
        return new Report
        {
            TeacherName = TeacherName,
            AcademicYear = AcademicYear,
            Semester = Semester,

            Rows = Rows
                .Select(row => row.ToModel())
                .ToList()
        };
    }

    // Восстановление отчёта из модели

    public void LoadFromModel(Report report)
    {
        var loadedRows = report.Rows
            .Select(ReportRowViewModel.FromModel)
            .ToList();

        isLoading = true;

        try
        {
            TeacherName =
                report.TeacherName ?? string.Empty;

            AcademicYear =
                report.AcademicYear ?? string.Empty;

            Semester = report.Semester;

            SelectedRow = null;

            Rows.Clear();

            foreach (var row in loadedRows)
            {
                Rows.Add(row);
            }

            SelectedRow = Rows.FirstOrDefault();
        }
        finally
        {
            isLoading = false;

            RefreshReport();
        }
    }

    // Получение текущего состояния отчёта

    public string CaptureState()
    {
        return JsonSerializer.Serialize(ToModel());
    }

    // Запоминание сохранённого состояния

    public void MarkAsSaved(string? state = null)
    {
        savedState = state ?? CaptureState();

        RefreshDirtyState();
    }

    // Проверка несохранённых изменений

    private void RefreshDirtyState()
    {
        IsDirty = CaptureState() != savedState;
    }

    // Сбор предупреждений

    private List<string> CollectWarnings()
    {
        var result = new List<string>();

        for (int i = 0; i < Rows.Count; i++)
        {
            var row = Rows[i];

            if (row.HasWarning)
            {
                result.Add(
                    $"Строка {i + 1}: {row.WarningMessage}"
                );
            }
        }

        return result;
    }

    // Обновление отчёта

    private void RefreshReport()
    {
        if (isLoading)
            return;

        var report = ToModel();

        Summary = CalculationService.CalculateSummary(report);

        Errors = ValidationService.ValidateReport(report);

        Warnings = CollectWarnings();

        RefreshDirtyState();
    }

    // Реакция на изменение общих сведений

    partial void OnTeacherNameChanged(string value)
        => RefreshReport();

    partial void OnAcademicYearChanged(string value)
        => RefreshReport();

    partial void OnSemesterChanged(int value)
        => RefreshReport();

    // Обновление состояния ошибок

    partial void OnErrorsChanged(List<string> value)
    {
        OnPropertyChanged(nameof(IsValid));
        OnPropertyChanged(nameof(HasErrors));
        OnPropertyChanged(nameof(ValidationMessage));

        RefreshStatus();
    }

    // Обновление состояния предупреждений

    partial void OnWarningsChanged(List<string> value)
    {
        OnPropertyChanged(nameof(HasWarnings));
        OnPropertyChanged(nameof(WarningMessage));

        RefreshStatus();
    }

    // Обновление общего состояния отчёта

    private void RefreshStatus()
    {
        OnPropertyChanged(nameof(IsComplete));
        OnPropertyChanged(nameof(StatusMessage));
    }
}