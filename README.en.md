<div align="center">

<img src="assets/logo.png" width="96" alt="Daily Wallpaper for Bing icon">

# Daily Wallpaper for Bing

**Crisp 1080P and 4K UHD daily landscape wallpapers for your desktop, quietly kept fresh.**

A Store-compliant native desktop utility built for **Microsoft Store (Windows 10 / 11 `x64` & `ARM64`)** and **Mac App Store (macOS 13+ Universal)**.<br>
Zero ads, zero telemetry, and zero personal data collection — fetches daily featured wallpapers on your schedule and keeps your desktop fresh.<br>
<sub>Developed with the assistance of <b>Google Antigravity</b>.</sub>

[中文](README.md) · **English** · [Privacy Policy](PRIVACY.md) · [Store Submission Guide](STORE_SUBMISSION_GUIDE.md)

<a href="LICENSE"><img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-555555?style=flat-square"></a>
<img alt="Windows 10 / 11 MSIX x64 & ARM64" src="https://img.shields.io/badge/Microsoft%20Store-MSIX%20x64%20%7C%20ARM64-0284c7?style=flat-square&logo=windows&logoColor=white">
<img alt="macOS 13+ Universal" src="https://img.shields.io/badge/macOS%2013%2B-Universal%20Sandbox-111827?style=flat-square&logo=apple&logoColor=white">
<img alt="Built with Google Antigravity" src="https://img.shields.io/badge/Built%20with-Google%20Antigravity-4285F4?style=flat-square&logo=google&logoColor=white">

</div>

## Features

- **Separate 1080P and 4K UHD folders**: download `1080P` only, `4K UHD` only, or both at once (preferring 4K for your desktop), organized neatly inside `Pictures/DailyWallpaperForBing` or any custom folders you choose.
- **Startup-delayed fetch & manual daily schedule**: optionally fetch the latest wallpaper `x` minute(s) after app launch (default `1` min) and schedule a daily 24-hour `HH:mm` refresh (default `08:00`).
- **Fetch wallpapers from past days**: batch-download the past `3`, `7`, or `14` days of wallpapers in one click from Settings.
- **16 regions, 5 UI languages & Day/Night themes**: live switching between **Simplified Chinese, Traditional Chinese, English, Japanese, and Korean** (with pure target-language wallpaper stories and region labels), plus **Light (Day)** and **Dark (Night)** themes.
- **Store-first compliance architecture**:
  - **Native Store packages**: unified `x64 + ARM64` `.msixbundle` for Microsoft Store and Universal (`arm64 + x86_64`) sandboxed `.app` bundle for Mac App Store;
  - **Native OS startup management**: uses MSIX `desktop:StartupTask` on Windows (managed in *Windows Settings → Apps → Startup* without touching registry `Run` keys) and `SMAppService.mainApp` on macOS;
  - **Privacy by design**: no accounts, no analytics trackers, and no external self-updater — governed by [PRIVACY.md](PRIVACY.md).

## Build & Package

### Windows (Microsoft Store `MSIX` / `.msixbundle`)

Requires `.NET 8 SDK` and `Windows 10/11 SDK` (or run the **Build Microsoft Store MSIX** workflow directly on GitHub Actions):

```powershell
# Run automated Store-compliance & unit tests
dotnet run --project tests/DailyWallpaperForBing.Tests/DailyWallpaperForBing.Tests.csproj -c Release

# Build x64.msix, arm64.msix, and unified DailyWallpaperForBing_1.0.0.0_x64_arm64.msixbundle
powershell -ExecutionPolicy Bypass -File .\build_msix.ps1
```

### macOS (Universal App Sandbox Bundle)

```bash
# Build Universal (arm64 + x86_64) .app bundle and run built-in --self-test
bash macos/build_mas_app.sh 1.0.0
```

## Project Layout

- `src/DailyWallpaperForBing/`: Windows WPF desktop app (`.NET 8`, zero third-party NuGet dependencies)
- `packaging/msix/`: Microsoft Store `AppxManifest` template, `store_identity.json`, and Store visual assets
- `tests/DailyWallpaperForBing.Tests/`: automated tests for Store compliance, 5-language purity, scheduling, and retention cleanup
- `macos/`: Mac App Store sandbox-ready native Swift + SwiftUI project and `DailyWallpaperForBing.entitlements`
- `PRIVACY.md`: bilingual Privacy Policy ready for Microsoft Partner Center and App Store Connect

## License & Disclaimer

[MIT](LICENSE).

Daily Wallpaper for Bing is an independent third-party open-source application and is not affiliated with, sponsored by, or endorsed by Microsoft Corporation or Apple Inc. Daily featured photographs and captions remain the copyright of Microsoft Bing and their respective photographers/agencies, intended solely for personal desktop wallpaper use.
