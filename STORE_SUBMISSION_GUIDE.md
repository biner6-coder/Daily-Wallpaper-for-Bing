# Microsoft Store 与 Apple Mac App Store 上架实操指南

本工程已经完成了所有面向官方应用商店审核的代码合规改造（独立原创图标、合规品牌名 `Daily Wallpaper for Bing`、移除外部自更新、接入系统原生 `StartupTask` / `SMAppService` 开机自启、补齐中英双语《隐私政策》）。

按下面步骤操作，只需几分钟即可在微软合作伙伴中心完成提审！

---

## 一、上架 Microsoft Store（个人开发者 0 费用）

### 第 1 步：在微软合作伙伴中心预留名称并获取 3 个应用身份值

1. 登录 [Microsoft Partner Center（合作伙伴中心）](https://partner.microsoft.com/dashboard/windowsoverview)。
2. 点击 **新建应用（Create a new app）→ MSIX or PWA app**，输入预留名称：
   - **`Daily Wallpaper for Bing`**
3. 创建成功后，点击左侧菜单的 **产品管理（Product management）→ 产品标识（Product identity）**，复制页面上的 3 行字符串：
   - **`Package/Identity/Name`**（例如：`12345YourName.DailyWallpaperforBing`）
   - **`Package/Identity/Publisher`**（例如：`CN=XXXXXXXX-XXXX-XXXX-XXXX-XXXXXXXXXXXX`）
   - **`Package/Properties/PublisherDisplayName`**（你在微软开发者后台填写的发布者显示名）

### 第 2 步：在 GitHub Actions 一键云端生成最终提交用 `.msixbundle` 包

你不需要在本地安装庞大的 Windows 11 SDK，直接用本仓库配好的云端打包即可：

1. 打开本仓库的 **Actions → Build Microsoft Store MSIX (x64 & arm64)** 页面。
2. 点击右侧 **Run workflow**，将第 1 步复制的 3 个值填入输入框：
   - `identity_name`：粘贴 `Package/Identity/Name`
   - `publisher`：粘贴 `CN=...`
   - `publisher_display_name`：粘贴 `PublisherDisplayName`
   - `msix_version`：保持 `1.0.0.0`（微软商店要求第四位固定为 `.0`）
   *(提示：你也可以把这 3 个值永久保存进仓库的 `packaging/msix/store_identity.json` 文件中。)*
3. 等待约 2 分钟构建变绿后，点击进入该次运行记录，在底部 **Artifacts** 下载 `DailyWallpaperForBing-MicrosoftStore-MSIX.zip`，解压后得到：
   - **`DailyWallpaperForBing_1.0.0.0_x64_arm64.msixbundle`**（同时原生支持 Intel/AMD `x64` 电脑与骁龙 `ARM64` 电脑！）

### 第 3 步：在合作伙伴中心填写提审表单并提交审核

1. **Packages（程序包）**：直接把 `DailyWallpaperForBing_1.0.0.0_x64_arm64.msixbundle` 拖进去上传（无需自己在本地购买代码签名证书，微软商店审核通过后会自动用微软官方商店证书签名！）。
2. **Properties（属性）**：
   - 类别选 **Personalization（个性化）→ Themes & wallpapers（主题与壁纸）**；
   - **Privacy policy URL（隐私政策网址，必填！）** 填入本仓库的公开链接：  
     `https://github.com/biner6-coder/Daily-Wallpaper-for-Bing/blob/main/PRIVACY.md`
3. **Age ratings（年龄分级）**：问卷全部选“无暴力/无成人/无用户交互聊天/无内购”，自动获得全年龄（`3+ / Everyone`）分级。
4. **Store listings（商店商品详情）**：
   - 上传桌面截图（至少 1 张 `1366×768` 或更高分辨率的应用界面截图）；
   - 商店展示图标可直接上传仓库 `image/StoreListing_300x300.png`；
   - 简介末尾建议附上一句：`Independent third-party app, not affiliated with Microsoft Corporation.`
5. **Notes for certification（审核备注，加快 `runFullTrust` 人工过审的小技巧）**：
   - 在提交前的“审核员备注”框粘贴一段简短英文说明，审核员通常 1～2 个工作日即一次通过：
     > *Daily Wallpaper for Bing is a lightweight WPF (.NET 8) desktop utility using `runFullTrust` to invoke Win32 `SystemParametersInfo(SPI_SETDESKWALLPAPER)` so the user's desktop wallpaper can be updated automatically on their chosen schedule. It collects zero user data and has no external self-updater.*

---

## 二、未来上架 Apple Mac App Store 准备说明

本仓库的 `macos/` 目录已提前按 **Mac App Store 沙盒规范** 改造完毕：
- 已启用 `macos/DailyWallpaperForBing.entitlements`（包含 `com.apple.security.app-sandbox`、`network.client`、`files.pictures.read-write`、`files.user-selected.read-write`）；
- 开机自启已采用苹果沙盒合规的原生 `SMAppService.mainApp` 接口；
- 已支持自动打包 `arm64 + x86_64` 合一的 **Universal 通用二进制 `.app`**（见 `.github/workflows/build-macos-store.yml`）。

将来开通 Apple Developer Program（$99/年）后：
1. 在 App Store Connect 新建 macOS App（Bundle ID：`com.biner6.dailywallpaperforbing`），隐私政策同样填写 `PRIVACY.md` 链接；
2. 使用 `3rd Party Mac Developer Application` 与 `3rd Party Mac Developer Installer` 证书对 `.app` 签名并通过 `productbuild` 生成 `.pkg`，用 Apple **Transporter** 上传提审即可。
