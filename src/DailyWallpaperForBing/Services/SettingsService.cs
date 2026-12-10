using System.IO;
using System.Text.Json;
using DailyWallpaperForBing.Models;

namespace DailyWallpaperForBing.Services;

public sealed class SettingsService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    private readonly object _lock = new();
    private readonly string _settingsPath;

    public SettingsService(string? customSettingsPath = null)
    {
        _settingsPath = customSettingsPath ?? AppPaths.SettingsFilePath;
    }

    public AppSettings Load()
    {
        lock (_lock)
        {
            try
            {
                if (File.Exists(_settingsPath))
                {
                    var json = File.ReadAllText(_settingsPath);
                    var loaded = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions);
                    if (loaded is not null)
                    {
                        loaded.Normalize();
                        return loaded;
                    }
                }
            }
            catch (Exception ex)
            {
                LoggerService.Error("Failed to read settings.json, restoring defaults", ex);
            }

            var defaults = new AppSettings();
            defaults.Normalize();
            Save(defaults);
            return defaults;
        }
    }

    public void Save(AppSettings settings)
    {
        lock (_lock)
        {
            settings.Normalize();
            var dir = Path.GetDirectoryName(_settingsPath);
            if (!string.IsNullOrWhiteSpace(dir))
            {
                Directory.CreateDirectory(dir);
            }

            var tempPath = _settingsPath + ".tmp";
            var json = JsonSerializer.Serialize(settings, JsonOptions);
            File.WriteAllText(tempPath, json);
            File.Move(tempPath, _settingsPath, overwrite: true);
        }
    }
}
