using System.Diagnostics;
using System.IO;
using Microsoft.Win32;

namespace DailyWallpaperForBing.Services;

public static class AutoStartService
{
    private const string RunRegistryPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    public const string ValueName = "DailyWallpaperForBing";

    /// <summary>
    /// When running inside a Microsoft Store MSIX package, Windows manages startup natively via
    /// the manifest uap5:StartupTask ("DailyWallpaperStartup") without modifying HKCU\...\Run.
    /// </summary>
    public static void SyncAutoStart(bool enable, string? explicitExePath = null)
    {
        if (StorePackageHelper.IsRunningAsMsixPackage())
        {
            LoggerService.Info("MSIX Store package active: startup managed natively via Windows StartupTask.");
            return;
        }

        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunRegistryPath, writable: true)
                            ?? Registry.CurrentUser.CreateSubKey(RunRegistryPath, writable: true);

            if (key is null)
                return;

            if (enable)
            {
                var exePath = explicitExePath ?? Environment.ProcessPath ?? Process.GetCurrentProcess().MainModule?.FileName;
                if (!string.IsNullOrWhiteSpace(exePath) && File.Exists(exePath))
                {
                    key.SetValue(ValueName, $"\"{exePath}\" --minimized", RegistryValueKind.String);
                }
            }
            else
            {
                if (key.GetValue(ValueName) is not null)
                {
                    key.DeleteValue(ValueName, throwOnMissingValue: false);
                }
            }
        }
        catch (Exception ex)
        {
            LoggerService.Warn($"Auto-start sync warning: {ex.Message}");
        }
    }

    public static void OpenWindowsStartupSettings()
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "ms-settings:startupapps",
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            LoggerService.Warn($"Failed to open ms-settings:startupapps: {ex.Message}");
        }
    }
}
