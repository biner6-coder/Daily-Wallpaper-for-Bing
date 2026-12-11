<div align="center">

<img src="assets/logo.png" width="96" alt="Daily Wallpaper for Bing icon">

# Daily Wallpaper for Bing

**Crisp 1080P and 4K UHD daily landscape wallpapers for Windows 10 & 11, quietly kept fresh.**

A Store-compliant native desktop utility built for **Microsoft Store (Windows 10 / 11 `x64` & `ARM64`)**.<br>
Zero ads, zero telemetry, and zero personal data collection — fetches daily featured wallpapers on your schedule and keeps your desktop fresh.<br>
<sub>Developed with the assistance of <b>Google Antigravity</b>.</sub>

[中文](README.md) · **English** · [Privacy Policy](PRIVACY.md) · [Store Submission Guide](STORE_SUBMISSION_GUIDE.md)

<p>
  <a href="https://apps.microsoft.com/detail/9PGX87X46SH8">
    <img src="https://get.microsoft.com/images/en-us%20dark.svg" width="210" alt="Get it from Microsoft Store" />
  </a>
</p>

<a href="https://apps.microsoft.com/detail/9PGX87X46SH8"><img alt="Available on Microsoft Store" src="https://img.shields.io/badge/Microsoft%20Store-Available%20Now-0284c7?style=flat-square&logo=windows&logoColor=white"></a>
<a href="LICENSE"><img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-555555?style=flat-square"></a>
<img alt="Windows 10 / 11 MSIX x64 & ARM64" src="https://img.shields.io/badge/Windows%2010%20%2F%2011-x64%20%7C%20ARM64-0078d4?style=flat-square&logo=windows&logoColor=white">
<img alt="Built with Google Antigravity" src="https://img.shields.io/badge/Built%20with-Google%20Antigravity-4285F4?style=flat-square&logo=google&logoColor=white">

![Daily Wallpaper for Bing Today view](image/Store_Screenshot_1_Today_Light.png)

| Light Theme (Day) | Dark Theme (Night) |
|:---:|:---:|
| <img src="image/Store_Screenshot_3_Settings_Light.png" alt="Light theme settings"> | <img src="image/Store_Screenshot_5_Settings_Dark.png" alt="Dark theme settings"> |

</div>

## Features

<p align="center">
  <img src="image/Store_Screenshot_2_History_Light.png" width="88%" alt="Downloaded Wallpaper History">
</p>

- **Separate 1080P and 4K UHD folders**: download `1080P` only, `4K UHD` only, or both at once (preferring 4K for your desktop), organized neatly inside `Pictures\DailyWallpaperForBing` or any custom folders you choose.
- **Startup-delayed fetch & manual daily schedule**: optionally fetch the latest wallpaper `x` minute(s) after app launch (default `1` min) and schedule a daily 24-hour `HH:mm` refresh (default `08:00`).
- **Fetch wallpapers from past days**: batch-download the past `3`, `7`, or `14` days of wallpapers in one click from Settings.
- **16 regions, 5 UI languages & Day/Night themes**: live switching between **Simplified Chinese, Traditional Chinese, English, Japanese, and Korean** (with pure target-language wallpaper stories and region labels), plus **Light (Day)** and **Dark (Night)** themes.
- **Microsoft Store compliance architecture**:
  - **Native MSIX bundle**: unified `x64 + ARM64` `.msixbundle` package for Microsoft Store;
  - **Native Windows startup management**: uses MSIX `desktop:StartupTask` (managed directly in *Windows Settings → Apps → Startup* without modifying registry `Run` keys);
  - **Privacy by design**: no accounts, no analytics trackers, and no external self-updater — governed by [PRIVACY.md](PRIVACY.md).

## Install

Get **Daily Wallpaper for Bing** for free directly from the **Microsoft Store** (natively supports both `x64` and `ARM64` Windows 10 & Windows 11 PCs with automatic Store updates):

- **Microsoft Store**: https://apps.microsoft.com/detail/9PGX87X46SH8

## Build & Package (Microsoft Store `MSIX` / `.msixbundle`)

Written in native C# / `.NET 8 WPF` with **zero third-party NuGet dependencies**. Building locally requires `.NET 8 SDK` and `Windows 10/11 SDK` (or run the **Build Microsoft Store MSIX** workflow directly on GitHub Actions):

```powershell
# Run automated Store-compliance & unit tests
dotnet run --project tests/DailyWallpaperForBing.Tests/DailyWallpaperForBing.Tests.csproj -c Release

# Build x64.msix, arm64.msix, and unified DailyWallpaperForBing_1.0.0.0_x64_arm64.msixbundle
powershell -ExecutionPolicy Bypass -File .\build_msix.ps1
```

## Project Layout

- `src/DailyWallpaperForBing/`: Windows WPF desktop app (`.NET 8`, zero third-party NuGet dependencies)
- `packaging/msix/`: Microsoft Store `AppxManifest` template, `store_identity.json`, and Store visual assets
- `tests/DailyWallpaperForBing.Tests/`: automated tests for Store compliance, 5-language purity, scheduling, and retention cleanup
- `PRIVACY.md`: bilingual Privacy Policy ready for Microsoft Partner Center

## License & Disclaimer

[MIT](LICENSE).

Daily Wallpaper for Bing is an independent third-party open-source application and is not affiliated with, sponsored by, or endorsed by Microsoft Corporation. Daily featured photographs and captions remain the copyright of Microsoft Bing and their respective photographers/agencies, intended solely for personal desktop wallpaper use.
