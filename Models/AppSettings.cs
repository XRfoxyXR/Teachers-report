namespace Teachers_report.Models;

public class AppSettings
{
    public AppTheme Theme { get; set; } = AppTheme.System;

    public bool RememberTeacherName { get; set; } = true;

    public string TeacherName { get; set; } = string.Empty;

    public bool RememberWindowSize { get; set; } = true;

    public bool RememberWindowPosition { get; set; } = true;

    public double WindowWidth { get; set; } = 1200;

    public double WindowHeight { get; set; } = 800;

    public int? WindowX { get; set; }

    public int? WindowY { get; set; }

    public bool IsWindowMaximized { get; set; }
}