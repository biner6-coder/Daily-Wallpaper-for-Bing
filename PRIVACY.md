# Privacy Policy / 隐私政策

**Application Name / 应用名称**: Daily Wallpaper for Bing  
**Platform / 适用平台**: Windows 10 & Windows 11 (Microsoft Store)  
**Developer / 开发者**: biner6-coder  
**Effective Date / 生效日期**: December 10, 2026  

---

## 中文版（隐私政策）

**Daily Wallpaper for Bing** 是一款面向 Windows 10 与 Windows 11 的本地桌面壁纸工具。我们严格遵守 Microsoft Store 的隐私保护规范，特此说明如下：

### 1. 我们不收集任何个人数据
- 本应用**不提供也不要求注册账号**。
- 本应用**不收集、不存储、不上传、不出售**您的任何个人身份信息、设备标识符、位置数据、浏览记录或使用行为遥测数据。
- 本应用**未接入任何第三方广告 SDK、统计分析 SDK 或追踪器**。

### 2. 网络访问用途说明
本应用声明 `internetClient` 网络访问权限的**唯一用途**是：
- 直接向微软必应公开的每日壁纸接口（`https://www.bing.com/HPImageArchive.aspx` / `https://cn.bing.com/HPImageArchive.aspx`）获取当日及近期公开壁纸图片、标题与摄影师版权信息，并将壁纸下载到您本机指定的文件夹。

### 3. 本地文件与系统权限说明
- **图片存储目录**：应用默认将下载的 1080P 与 4K 壁纸保存在您电脑本地的「图片（Pictures）」目录（或您主动通过系统文件夹选择器指定的本地目录）中，所有图片与配置均仅保存在您的本地设备上。
- **更换桌面壁纸**：应用仅调用 Windows 标准桌面壁纸接口（`SystemParametersInfo`）更换您本地电脑的桌面背景，不会读取或上传您设备中的其他私人照片或文件。

### 4. 商标与独立性声明
Daily Wallpaper for Bing 是独立的第三方工具应用，与 Microsoft Corporation 不存在隶属、赞助或官方背书关系。每日壁纸图片与故事版权归微软必应及各摄影师原作者所有，仅供个人桌面壁纸欣赏使用。

### 5. 联系方式
如对本隐私政策有任何疑问，可通过项目开源页面提交 Issue 联系开发者：  
https://github.com/biner6-coder/Daily-Wallpaper-for-Bing/issues

---

## English Version (Privacy Policy)

**Daily Wallpaper for Bing** is a Windows 10 & Windows 11 desktop utility built with privacy by design. We do not collect, track, or monetize your personal data.

### 1. Zero Personal Data Collection
- **No Accounts**: The app does not require registration, sign-in, or user accounts.
- **No Tracking or Telemetry**: We do **not** collect, transmit, store, or share any personally identifiable information (PII), device identifiers, IP logs, location data, or usage analytics.
- **No Ads or Third-Party SDKs**: The app contains zero advertising SDKs and zero third-party analytics trackers.

### 2. Network Access Purpose
The app uses internet connectivity (`internetClient`) **solely** to:
- Request publicly available daily featured wallpaper metadata and high-resolution image files directly from Microsoft Bing's public image archive (`https://www.bing.com/HPImageArchive.aspx` and `https://cn.bing.com/HPImageArchive.aspx`).

### 3. Local Storage & Permissions
- **Local Wallpaper Folders**: Downloaded 1080P and 4K wallpaper images, along with your preferences (`settings.json`) and local wallpaper history (`history.json`), are stored exclusively on your own PC inside your `Pictures` folder (or another local folder explicitly chosen by you).
- **Desktop Wallpaper API**: The app invokes the standard Windows desktop wallpaper API (`SystemParametersInfo`) solely to apply the downloaded wallpaper to your desktop. It never scans, reads, or uploads your personal photos or documents.

### 4. Trademark & Independence Disclaimer
Daily Wallpaper for Bing is an independent third-party application and is not affiliated with, sponsored by, or endorsed by Microsoft Corporation. Featured photographs and captions remain the copyright of Microsoft Bing and their respective photographers/agencies and are provided for personal desktop wallpaper use only.

### 5. Contact Us
If you have any questions regarding this Privacy Policy, please reach out via our GitHub Issues page:  
https://github.com/biner6-coder/Daily-Wallpaper-for-Bing/issues
