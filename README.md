<div align="center">

<img src="assets/logo.png" width="96" alt="Daily Wallpaper for Bing 图标">

# Daily Wallpaper for Bing

**每天自动换上精选 1080P 与 4K 超清风景壁纸，安静待在托盘与菜单栏里。**

面向 **Microsoft Store（Windows 10 / 11 `x64` & `ARM64`）** 与 **Mac App Store（macOS 13+ Universal）** 合规规范打造的桌面壁纸工具。<br>
无广告、零遥测追踪、零个人数据收集，按你设定的时间自动拉取高清壁纸并更新桌面背景。<br>
<sub>本软件使用 <b>Google Antigravity</b> 辅助开发。</sub>

**中文** · [English](README.en.md) · [隐私政策](PRIVACY.md) · [商店上架指南](STORE_SUBMISSION_GUIDE.md)

<a href="LICENSE"><img alt="许可证 MIT" src="https://img.shields.io/badge/%E8%AE%B8%E5%8F%AF%E8%AF%81-MIT-555555?style=flat-square"></a>
<img alt="Windows 10 / 11 MSIX x64 & ARM64" src="https://img.shields.io/badge/Microsoft%20Store-MSIX%20x64%20%7C%20ARM64-0284c7?style=flat-square&logo=windows&logoColor=white">
<img alt="macOS 13+ Universal" src="https://img.shields.io/badge/macOS%2013%2B-Universal%20Sandbox-111827?style=flat-square&logo=apple&logoColor=white">
<img alt="Built with Google Antigravity" src="https://img.shields.io/badge/Built%20with-Google%20Antigravity-4285F4?style=flat-square&logo=google&logoColor=white">

</div>

## 特性

- **1080P 与 4K 超清分目录保存**：支持仅下载 `1080P`、仅下载 `4K UHD` 或同时保存双清晰度（同时下载时默认优先应用 4K 壁纸），默认保存在系统「图片 (Pictures)」目录下，也可自由指定任意本地文件夹。
- **启动延迟更新与手动定时更换**：支持启动应用 `x` 分钟后自动获取更新一次最新壁纸（默认 1 分钟），同时支持手动输入 24 小时制每日定时更换时间（默认 `08:00`）。
- **拉取前几天的壁纸**：在设置页一键批量拉取前 `3 / 7 / 14` 天高清壁纸至本地历史画廊，随时点击切换。
- **16 个地区图源与五国语言切换**：内置 **简体中文、繁體中文、English、日本語、한국어** 五种界面语言（含壁纸标题、摄影师版权故事与地区名称纯正本地化）及 **白天 / 黑夜** 双配色主题。
- **官方应用商店合规架构**：
  - **原生商店打包**：提供 Windows `x64 + ARM64` 合一 `.msixbundle` 上架包与 macOS `Universal` 沙盒应用包；
  - **系统原生自启**：Windows 端采用 MSIX `desktop:StartupTask`（直接在“系统设置 → 应用 → 启动”管理，零注册表污染），macOS 端采用 `SMAppService.mainApp`；
  - **零隐私收集与外部自更新**：无账号、无统计追踪、无绕过商店的外部自更新模块，完整遵循 [隐私政策 (PRIVACY.md)](PRIVACY.md)。

## 构建与打包

### Windows（Microsoft Store `MSIX` / `.msixbundle`）

需 `.NET 8 SDK` 与 `Windows 10/11 SDK`（或直接在 GitHub Actions 运行 **Build Microsoft Store MSIX** 工作流免环境云端生成）：

```powershell
# 运行商店合规与单元测试套件
dotnet run --project tests/DailyWallpaperForBing.Tests/DailyWallpaperForBing.Tests.csproj -c Release

# 生成 x64.msix、arm64.msix 以及合并提审包 DailyWallpaperForBing_1.0.0.0_x64_arm64.msixbundle
powershell -ExecutionPolicy Bypass -File .\build_msix.ps1
```

详细的微软合作伙伴中心（Partner Center）关联标识与提审步骤请参阅 **[STORE_SUBMISSION_GUIDE.md](STORE_SUBMISSION_GUIDE.md)**。

### macOS（Universal App Sandbox Bundle）

```bash
# 编译 arm64 + x86_64 通用二进制 .app 并运行内置 --self-test 自检
bash macos/build_mas_app.sh 1.0.0
```

## 目录结构

- `src/DailyWallpaperForBing/`：Windows 主程序（C# / `.NET 8 WPF`，零第三方 NuGet 依赖）
- `packaging/msix/`：微软商店 `AppxManifest` 模板、`store_identity.json` 与全尺寸商店视觉资产
- `tests/DailyWallpaperForBing.Tests/`：商店合规、五国语言、定时规则与保留期清理自动化测试
- `macos/`：面向 Mac App Store 沙盒规范的原生 Swift + SwiftUI 工程与 `DailyWallpaperForBing.entitlements`
- `PRIVACY.md`：中英双语《隐私政策》（可直接用于 Microsoft Store 与 App Store 审核表单）
- `STORE_SUBMISSION_GUIDE.md`：Microsoft Store 与 Apple Mac App Store 提审实操手册

## 许可与声明

[MIT](LICENSE)。

Daily Wallpaper for Bing 是独立的第三方开源应用，与 Microsoft Corporation 或 Apple Inc. 不存在隶属、赞助或官方背书关系。每日精选图片及故事文字版权归微软必应（Microsoft Bing）及各摄影师原作者所有，仅供个人桌面壁纸欣赏使用。
