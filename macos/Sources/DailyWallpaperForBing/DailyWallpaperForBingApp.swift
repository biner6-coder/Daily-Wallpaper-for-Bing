import AppKit
import Combine
import SwiftUI

@main
enum DailyWallpaperForBingMain {
    static func main() {
        if CommandLine.arguments.contains("--self-test") {
            let code = SelfTestRunner.run()
            exit(code)
        }

        let app = NSApplication.shared
        let delegate = AppDelegate()
        app.delegate = delegate
        app.run()
    }
}

@MainActor
final class AppDelegate: NSObject, NSApplicationDelegate, NSWindowDelegate {
    private var viewModel: WallpaperViewModel!
    private var mainWindow: NSWindow?
    private var statusItem: NSStatusItem?
    private var cancellables = Set<AnyCancellable>()
    private var isQuitting = false

    func applicationDidFinishLaunching(_ notification: Notification) {
        viewModel = WallpaperViewModel()
        setupStatusBarMenu()

        LocalizationManager.shared.$currentLanguage
            .receive(on: RunLoop.main)
            .sink { [weak self] _ in
                self?.rebuildStatusMenu()
            }
            .store(in: &cancellables)

        let startMinimized = CommandLine.arguments.contains("--minimized") || CommandLine.arguments.contains("-minimized")
        if startMinimized {
            NSApp.setActivationPolicy(.accessory)
        } else {
            NSApp.setActivationPolicy(.regular)
            showMainWindow()
        }
    }

    func applicationShouldHandleReopen(_ sender: NSApplication, hasVisibleWindows flag: Bool) -> Bool {
        if !flag {
            showMainWindow()
        }
        return true
    }

    func windowShouldClose(_ sender: NSWindow) -> Bool {
        if !isQuitting && viewModel.settings.minimizeToMenuBarOnClose {
            sender.orderOut(nil)
            NSApp.setActivationPolicy(.accessory)
            return false
        }
        return true
    }

    @objc func showMainWindow() {
        NSApp.setActivationPolicy(.regular)
        if mainWindow == nil {
            let contentView = MainView(vm: viewModel) { [weak self] in
                self?.quitApp()
            }
            let win = NSWindow(
                contentRect: NSRect(x: 0, y: 0, width: 1060, height: 730),
                styleMask: [.titled, .closable, .miniaturizable, .resizable],
                backing: .buffered,
                defer: false
            )
            win.title = AppInfo.displayName
            win.minSize = NSSize(width: 940, height: 640)
            win.center()
            win.delegate = self
            win.isReleasedWhenClosed = false
            win.contentView = NSHostingView(rootView: contentView)
            mainWindow = win
        }

        WallpaperViewModel.applyAppAppearance(theme: viewModel.settings.theme)
        mainWindow?.makeKeyAndOrderFront(nil)
        NSApp.activate(ignoringOtherApps: true)
    }

    private func setupStatusBarMenu() {
        let item = NSStatusBar.system.statusItem(withLength: NSStatusItem.squareLength)
        if let btn = item.button {
            if let url = Bundle.main.url(forResource: "logo", withExtension: "png"),
               let img = NSImage(contentsOf: url) {
                img.size = NSSize(width: 18, height: 18)
                btn.image = img
            } else {
                btn.image = NSImage(systemSymbolName: "photo.on.rectangle", accessibilityDescription: AppInfo.displayName)
            }
            btn.toolTip = AppInfo.displayName
        }
        statusItem = item
        rebuildStatusMenu()
    }

    private func rebuildStatusMenu() {
        let loc = LocalizationManager.shared
        let menu = NSMenu()

        let openItem = NSMenuItem(title: loc.t("TrayOpen"), action: #selector(showMainWindow), keyEquivalent: "")
        openItem.target = self
        menu.addItem(openItem)

        let updateItem = NSMenuItem(title: loc.t("TrayUpdateNow"), action: #selector(trayUpdateNow), keyEquivalent: "u")
        updateItem.target = self
        menu.addItem(updateItem)

        menu.addItem(.separator())

        let open1080Item = NSMenuItem(title: loc.t("TrayOpen1080"), action: #selector(trayOpen1080), keyEquivalent: "")
        open1080Item.target = self
        menu.addItem(open1080Item)

        let open4KItem = NSMenuItem(title: loc.t("TrayOpen4K"), action: #selector(trayOpen4K), keyEquivalent: "")
        open4KItem.target = self
        menu.addItem(open4KItem)

        menu.addItem(.separator())

        let quitItem = NSMenuItem(title: loc.t("TrayExit"), action: #selector(quitApp), keyEquivalent: "q")
        quitItem.target = self
        menu.addItem(quitItem)

        statusItem?.menu = menu
    }

    @objc private func trayUpdateNow() {
        Task { await viewModel.triggerUpdateNow(isManual: true) }
    }

    @objc private func trayOpen1080() {
        viewModel.openFolder(viewModel.settings.folder1080P)
    }

    @objc private func trayOpen4K() {
        viewModel.openFolder(viewModel.settings.folder4K)
    }

    @objc func quitApp() {
        isQuitting = true
        FolderAccessManager.shared.stopAll()
        NSApp.terminate(nil)
    }
}

enum SelfTestRunner {
    static func run() -> Int32 {
        print("=== Running macOS '\(AppInfo.displayName)' v\(AppInfo.version) (\(AppInfo.architecture)) Store Self-Test ===")
        var passed = 0
        var failed = 0

        func check(_ cond: Bool, _ msg: String) {
            if cond {
                passed += 1
                print("  [PASS] \(msg)")
            } else {
                failed += 1
                fputs("  [FAIL] \(msg)\n", stderr)
            }
        }

        check(AppInfo.displayName == "Daily Wallpaper for Bing", "Store-compliant display name verified")
        check(AppInfo.privacyPolicyUrl.hasSuffix("/PRIVACY.md"), "Privacy Policy URL configured")

        var def = AppSettings()
        def.normalize()
        check(def.downloadMode == .both && def.startupDelayFetchEnabled && def.formattedScheduleTime == "08:00",
              "Default settings initialized accurately")

        let sampleJSON = """
        {"images":[{"enddate":"20261210","urlbase":"/th?id=OHR.BeachSunrise_ROW101","copyright":"Sunny Palm Beach (© Getty)","title":"Info"}]}
        """.data(using: .utf8)!
        let parsed = BingApiService.parseArchiveJSON(data: sampleJSON, baseHost: "https://www.bing.com", region: "ko-KR")
        check(parsed.count == 1 && parsed[0].title == "Sunny Palm Beach" && parsed[0].extractAssetKey() == "OHR.BeachSunrise",
              "Bing JSON parser strips ROW 'Info' placeholder and extracts asset key")

        let trad = ChineseConverter.toTraditional("北极光下白雪覆盖的森林")
        check(trad.contains("極") && trad.contains("覆蓋"), "CoreFoundation Simplified-to-Traditional conversion works")

        let keys = ["SecGeneralTitle", "SecScheduleTitle", "SecDownloadTitle", "SecCleanupTitle", "SecAboutTitle", "BtnPrivacyPolicy", "AboutDisclaimer"]
        for lang in ["zh-CN", "zh-TW", "en-US", "ja-JP", "ko-KR"] {
            LocalizationManager.shared.apply(language: lang)
            let ok = keys.allSatisfy { LocalizationManager.shared.t($0) != $0 }
            let fmtOk = LocalizationManager.shared.f("CleanupDoneFmt", 5, 30, 12.34).contains("30")
            check(ok && fmtOk, "Language pack '\(lang)' resolves all Store UI keys & format strings")
        }
        check(RegionOption.supported.allSatisfy { !ChineseConverter.containsCjkOrKanaOrHangul($0.displayName(for: "en-US")) },
              "en-US region labels contain 100% pure English")

        print("=== Self-Test Results: \(passed) passed, \(failed) failed ===")
        return failed == 0 ? 0 : 1
    }
}
