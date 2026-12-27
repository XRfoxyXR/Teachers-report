using System;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;

namespace Teachers_report.Services;

public static class UpdateService
{
    private const string ApiUrl =
        "https://api.github.com/repos/XRfoxyXR/Teachers-report/releases/latest";

    public const string ReleasesUrl =
        "https://github.com/XRfoxyXR/Teachers-report/releases/latest";

    private static readonly HttpClient Client = new()
    {
        Timeout = TimeSpan.FromSeconds(10)
    };

    static UpdateService()
    {
        Client.DefaultRequestHeaders.UserAgent.ParseAdd(
            "Teachers-report/1.0");

        Client.DefaultRequestHeaders.Accept.ParseAdd(
            "application/vnd.github+json");
    }

    public static Version GetCurrentVersion()
    {
        var version = typeof(UpdateService)
            .Assembly
            .GetName()
            .Version;

        if (version == null)
            return new Version(1, 0, 0);

        return new Version(
            version.Major,
            version.Minor,
            Math.Max(0, version.Build));
    }

    public static async Task<UpdateResult> CheckAsync()
    {
        var currentVersion = GetCurrentVersion();

        try
        {
            using var response = await Client.GetAsync(ApiUrl);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return new UpdateResult(
                    UpdateStatus.NoRelease,
                    currentVersion,
                    null);
            }

            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            using var document = JsonDocument.Parse(json);

            if (!document.RootElement.TryGetProperty(
                    "tag_name", out var tagElement)
                || tagElement.ValueKind != JsonValueKind.String)
            {
                return new UpdateResult(
                    UpdateStatus.Error,
                    currentVersion,
                    null);
            }

            var tag = tagElement.GetString()?
                .Trim()
                .TrimStart('v', 'V');

            if (!Version.TryParse(tag, out var latestVersion))
            {
                return new UpdateResult(
                    UpdateStatus.Error,
                    currentVersion,
                    null);
            }

            var status = latestVersion > currentVersion
                ? UpdateStatus.UpdateAvailable
                : UpdateStatus.UpToDate;

            return new UpdateResult(
                status,
                currentVersion,
                latestVersion);
        }
        catch (Exception ex) when (
            ex is HttpRequestException
            or TaskCanceledException
            or JsonException)
        {
            return new UpdateResult(
                UpdateStatus.Error,
                currentVersion,
                null);
        }
    }
}

public enum UpdateStatus
{
    UpToDate,
    UpdateAvailable,
    NoRelease,
    Error
}

public record UpdateResult(
    UpdateStatus Status,
    Version CurrentVersion,
    Version? LatestVersion);