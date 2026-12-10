using System.Globalization;
using System.IO;
using DailyWallpaperForBing.Models;

namespace DailyWallpaperForBing.Services;

public sealed record CleanupResult(int DeletedFilesCount, long FreedBytes);

public static class CleanupService
{
    private static readonly string[] ImageExtensions = [".jpg", ".jpeg", ".png"];

    public static CleanupResult RunCleanup(AppSettings settings, DateTime? referenceToday = null)
    {
        if (!settings.AutoCleanupEnabled)
        {
            return new CleanupResult(0, 0);
        }

        return ExecuteCleanupForRetention(
            [settings.Folder1080P, settings.Folder4K],
            settings.RetentionDays,
            settings.CurrentWallpaperPath,
            referenceToday ?? DateTime.Today);
    }

    public static CleanupResult ExecuteCleanupForRetention(
        IEnumerable<string> folders,
        int retentionDays,
        string? protectedWallpaperPath,
        DateTime today)
    {
        var days = Math.Max(1, retentionDays);
        var cutoffDate = today.Date.AddDays(-(days - 1));

        var protectedFull = string.IsNullOrWhiteSpace(protectedWallpaperPath)
            ? null
            : SafeGetFullPath(protectedWallpaperPath);

        int deletedCount = 0;
        long freedBytes = 0;

        var uniqueFolders = folders
            .Where(f => !string.IsNullOrWhiteSpace(f))
            .Select(SafeGetFullPath)
            .Where(f => f is not null && Directory.Exists(f))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        foreach (var folder in uniqueFolders)
        {
            IEnumerable<string> files;
            try
            {
                files = Directory.EnumerateFiles(folder!, "*.*", SearchOption.TopDirectoryOnly);
            }
            catch
            {
                continue;
            }

            foreach (var file in files)
            {
                var ext = Path.GetExtension(file);
                if (!ImageExtensions.Contains(ext, StringComparer.OrdinalIgnoreCase))
                    continue;

                var fullPath = SafeGetFullPath(file);
                if (protectedFull is not null && string.Equals(fullPath, protectedFull, StringComparison.OrdinalIgnoreCase))
                    continue;

                try
                {
                    var info = new FileInfo(file);
                    var fileDate = ResolveWallpaperDate(info);
                    if (fileDate < cutoffDate)
                    {
                        var len = info.Length;
                        info.Delete();
                        deletedCount++;
                        freedBytes += len;
                    }
                }
                catch
                {
                }
            }
        }

        return new CleanupResult(deletedCount, freedBytes);
    }

    public static DateTime ResolveWallpaperDate(FileInfo fileInfo)
    {
        var name = Path.GetFileNameWithoutExtension(fileInfo.Name);
        if (name.Length >= 10)
        {
            var prefix = name[..10];
            if (DateTime.TryParseExact(prefix, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
            {
                return parsed.Date;
            }
        }

        return fileInfo.LastWriteTime.Date;
    }

    private static string? SafeGetFullPath(string path)
    {
        try
        {
            return Path.GetFullPath(path);
        }
        catch
        {
            return null;
        }
    }
}
