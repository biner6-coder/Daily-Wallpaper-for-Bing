using System.Runtime.InteropServices;

namespace DailyWallpaperForBing.Models;

public static class AppInfo
{
    public const string DisplayName = "Daily Wallpaper for Bing";
    public const string StorageFolderName = "DailyWallpaperForBing";
    public const string Version = "1.0.0";
    public const string MsixVersion = "1.0.0.0";
    public const string GitHubRepoUrl = "https://github.com/biner6-coder/Daily-Wallpaper-for-Bing";
    public const string PrivacyPolicyUrl = "https://github.com/biner6-coder/Daily-Wallpaper-for-Bing/blob/main/PRIVACY.md";

    public static string Architecture =>
        RuntimeInformation.ProcessArchitecture == System.Runtime.InteropServices.Architecture.Arm64
            ? "windows-arm64"
            : "windows-x64";
}
