<div align="center">

<img src="assets/logo.png" width="96" alt="Daily Wallpaper for Bing 图标">

# Daily Wallpaper for Bing

**每天自动换上精选 1080P 与 4K 超清风景壁纸，安静待在 Windows 系统托盘里。**

专为 **Microsoft Store（Windows 10 / 11 `x64` & `ARM64`）** 合规规范打造的原生桌面壁纸工具。<br>
无广告、零遥测追踪、零个人数据收集，按你设定的时间自动拉取高清壁纸并更新桌面背景。<br>
<sub>本软件使用 <b>Google Antigravity</b> 辅助开发。</sub>

**中文** · [English](README.en.md) · [隐私政策](PRIVACY.md) · [微软商店上架指南](STORE_SUBMISSION_GUIDE.md)

<p>
  <a href="https://apps.microsoft.com/detail/9PGX87X46SH8">
    <img src="https://get.microsoft.com/images/zh-cn%20dark.svg" width="210" alt="从 Microsoft Store 获取" />
  </a>
</p>

<a href="https://apps.microsoft.com/detail/9PGX87X46SH8"><img alt="Microsoft Store 已上架" src="https://img.shields.io/badge/Microsoft%20Store-Available%20Now-0284c7?style=flat-square&logo=windows&logoColor=white"></a>
<a href="LICENSE"><img alt="许可证 MIT" src="https://img.shields.io/badge/%E8%AE%B8%E5%8F%AF%E8%AF%81-MIT-555555?style=flat-square"></a>
<img alt="Windows 10 / 11 MSIX x64 & ARM64" src="https://img.shields.io/badge/Windows%2010%20%2F%2011-x64%20%7C%20ARM64-0078d4?style=flat-square&logo=windows&logoColor=white">
<img alt="Built with Google Antigravity" src="https://img.shields.io/badge/Built%20with-Google%20Antigravity-4285F4?style=flat-square&logo=google&logoColor=white">

![Daily Wallpaper for Bing 今日壁纸界面](image/Store_Screenshot_1_Today_Light.png)

| 白天主题设置 | 黑夜主题设置 |
|:---:|:---:|
| <img src="image/Store_Screenshot_3_Settings_Light.png" alt="白天主题设置界面"> | <img src="image/Store_Screenshot_5_Settings_Dark.png" alt="黑夜主题设置界面"> |

</div>

## 特性

<p align="center">
  <img src="image/Store_Screenshot_2_History_Light.png" width="88%" alt="本地已下载历史壁纸画廊">
</p>

- **1080P 与 4K 超清分目录保存**：支持仅下载 `1080P`、仅下载 `4K UHD` 或同时保存双清晰度（同时下载时默认优先应用 4K 壁纸），默认保存在系统「图片 (Pictures)」目录下，也可自由指定任意本地文件夹。
- **启动延迟更新与手动定时更换**：支持启动应用 `x` 分钟后自动获取更新一次最新壁纸（默认 1 分钟），同时支持手动输入 24 小时制每日定时更换时间（默认 `08:00`）。
- **拉取前几天的壁纸**：在设置页一键批量拉取前 `3 / 7 / 14` 天高清壁纸至本地历史画廊，随时点击切换。
- **16 个地区图源与五国语言切换**：内置 **简体中文、繁體中文、English、日本語、한국어** 五种界面语言（含壁纸标题、摄影师版权故事与地区名称纯正本地化）及 **白天 / 黑夜** 双配色主题。
- **Microsoft Store 合规架构**：
  - **原生 MSIX 双架构打包**：一键生成同时包含 `x64` 与 `ARM64` 的 `.msixbundle` 微软商店上架包；
  - **系统原生自启**：采用 MSIX `desktop:StartupTask`（直接在“Windows 设置 → 应用 → 启动”管理，零注册表 `Run` 键污染）；
  - **零隐私收集与外部自更新**：无账号、无统计追踪、无绕过商店的外部自更新模块，完整遵循 [隐私政策 (PRIVACY.md)](PRIVACY.md)。

## 安装

直接从 **Microsoft Store（微软应用商店）** 免费获取安装（自动适配 Windows 10 / 11 `x64` 与 `ARM64` 设备，并支持商店自动更新）：

- **微软应用商店主页**：https://apps.microsoft.com/detail/9PGX87X46SH8

## 构建与打包（Microsoft Store `MSIX` / `.msixbundle`）

代码采用原生 C# / `.NET 8 WPF` 编写，**零第三方 NuGet 包依赖**。本地构建需 `.NET 8 SDK` 与 `Windows 10/11 SDK`（或直接在 GitHub Actions 运行 **Build Microsoft Store MSIX** 工作流免环境云端生成）：

```powershell
# 运行商店合规与单元测试套件
dotnet run --project tests/DailyWallpaperForBing.Tests/DailyWallpaperForBing.Tests.csproj -c Release

# 生成 x64.msix、arm64.msix 以及合并提审包 DailyWallpaperForBing_1.0.0.0_x64_arm64.msixbundle
powershell -ExecutionPolicy Bypass -File .\build_msix.ps1
```

详细的微软合作伙伴中心（Partner Center）关联标识与提审步骤请参阅 **[STORE_SUBMISSION_GUIDE.md](STORE_SUBMISSION_GUIDE.md)**。

## 目录结构

- `src/DailyWallpaperForBing/`：Windows 主程序（C# / `.NET 8 WPF`，零第三方 NuGet 依赖）
- `packaging/msix/`：微软商店 `AppxManifest` 模板、`store_identity.json` 与全尺寸商店视觉资产
- `tests/DailyWallpaperForBing.Tests/`：商店合规、五国语言、定时规则与保留期清理自动化测试
- `PRIVACY.md`：中英双语《隐私政策》（可直接用于 Microsoft Store 审核表单）
- `STORE_SUBMISSION_GUIDE.md`：Microsoft Store 提审实操手册

## 许可与声明

[MIT](LICENSE)。

Daily Wallpaper for Bing 是独立的第三方开源应用，与 Microsoft Corporation 不存在隶属、赞助或官方背书关系。每日精选图片及故事文字版权归微软必应（Microsoft Bing）及各摄影师原作者所有，仅供个人桌面壁纸欣赏使用。
