using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using DailyWallpaperForBing.Models;

namespace DailyWallpaperForBing.Services;

public static class ScreenshotExporter
{
    public static void ExportEnglishStoreScreenshots(string outputDir)
    {
        Directory.CreateDirectory(outputDir);
        var tempDir = Path.Combine(Path.GetTempPath(), $"DWFB_StoreShot_{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
        AppPaths.DataDirectory = Path.Combine(tempDir, "data");

        try
        {
            ThemeService.ApplyTheme(AppThemeMode.Light);
            LocalizationService.ApplyLanguage("en-US");

            var settingsSvc = new SettingsService();
            var settings = settingsSvc.Load();
            var demo1080 = @"C:\Users\Public\Pictures\DailyWallpaperForBing\1080P";
            var demo4K = @"C:\Users\Public\Pictures\DailyWallpaperForBing\4K";
            // Use temp actual folders for real files while showing clean realistic paths
            var actual1080 = Path.Combine(tempDir, "Pictures", "DailyWallpaperForBing", "1080P");
            var actual4K = Path.Combine(tempDir, "Pictures", "DailyWallpaperForBing", "4K");
            Directory.CreateDirectory(actual1080);
            Directory.CreateDirectory(actual4K);

            settings.Language = "en-US";
            settings.Region = "en-US";
            settings.Theme = AppThemeMode.Light;
            settings.Folder1080P = actual1080;
            settings.Folder4K = actual4K;

            var items = new List<WallpaperMetadata>();
            try
            {
                using var api = new BingApiService();
                var fetchedList = api.FetchRecentMetadataListAsync("en-US", count: 3, includeToday: true, uiLanguage: "en-US").GetAwaiter().GetResult();
                foreach (var meta in fetchedList)
                {
                    api.DownloadWallpapersAsync(meta, settings).GetAwaiter().GetResult();
                    items.Add(meta);
                }
            }
            catch
            {
                // Offline fallback with rich painted 1920x1080 landscapes
            }

            if (items.Count == 0)
            {
                var p1 = Path.Combine(actual4K, "2026-12-10_TropicalCoast_en-US_4K.jpg");
                CreateScenicImage(p1, variant: 0);
                items.Add(new WallpaperMetadata
                {
                    Id = "2026-12-10_en-US",
                    Date = DateTime.Today.ToString("yyyy-MM-dd"),
                    Title = "Turquoise Lagoon and Palm Coast at Sunrise",
                    Copyright = "Golden morning light over a tropical sandy bay (© Getty Images)",
                    CopyrightLink = "https://www.bing.com",
                    Region = "en-US",
                    LocalPath4K = p1,
                    LocalPath1080P = p1
                });

                var p2 = Path.Combine(actual4K, "2026-12-09_AlpinePeaks_en-US_4K.jpg");
                CreateScenicImage(p2, variant: 1);
                items.Add(new WallpaperMetadata
                {
                    Id = "2026-12-09_en-US",
                    Date = DateTime.Today.AddDays(-1).ToString("yyyy-MM-dd"),
                    Title = "Snow-Covered Alpine Ridge Above Morning Clouds",
                    Copyright = "Winter sunrise across high mountain peaks in Switzerland (© Offset/Shutterstock)",
                    Region = "en-US",
                    LocalPath4K = p2,
                    LocalPath1080P = p2,
                    FetchedAt = DateTime.Now.AddDays(-1)
                });

                var p3 = Path.Combine(actual4K, "2026-12-08_NorthernLights_en-US_4K.jpg");
                CreateScenicImage(p3, variant: 2);
                items.Add(new WallpaperMetadata
                {
                    Id = "2026-12-08_en-US",
                    Date = DateTime.Today.AddDays(-2).ToString("yyyy-MM-dd"),
                    Title = "Aurora Borealis Over Boreal Pine Forest",
                    Copyright = "Northern lights glowing above snow-draped trees in Lapland, Finland (© Getty Images)",
                    Region = "en-US",
                    LocalPath4K = p3,
                    LocalPath1080P = p3,
                    FetchedAt = DateTime.Now.AddDays(-2)
                });
            }

            var todayMeta = items[0];
            settings.CurrentWallpaperPath = todayMeta.PreferredLocalPath ?? string.Empty;
            settings.LastAutoUpdateDate = DateTime.Today.ToString("yyyy-MM-dd");
            settings.LastAutoUpdateAfterSchedule = true;
            settings.LastAutoUpdateRegion = "en-US";
            settingsSvc.Save(settings);

            var histSvc = new HistoryService();
            for (int i = items.Count - 1; i >= 0; i--)
            {
                histSvc.Upsert(items[i]);
            }

            // 1280 x 720 logical layout rendered at 1.5x DPI -> exact 1920 x 1080 Microsoft Store FHD PNG!
            const int logicalW = 1280;
            const int logicalH = 720;

            using var coordinator = new WallpaperCoordinatorService(settingsSvc, histSvc, new BingApiService(), enableTimers: false);
            var mainWin = new MainWindow(coordinator, histSvc, () => { })
            {
                WindowStartupLocation = WindowStartupLocation.Manual,
                Left = -10000,
                Top = -10000,
                ShowActivated = false,
                Width = logicalW,
                Height = logicalH
            };

            // Display clean Pictures path in the Settings folder boxes for screenshots
            if (mainWin.FindName("Folder1080TextBox") is System.Windows.Controls.TextBox tb1080) tb1080.Text = demo1080;
            if (mainWin.FindName("Folder4KTextBox") is System.Windows.Controls.TextBox tb4K) tb4K.Text = demo4K;

            mainWin.Show();
            mainWin.Measure(new System.Windows.Size(logicalW, logicalH));
            mainWin.Arrange(new Rect(0, 0, logicalW, logicalH));
            mainWin.UpdateLayout();

            PumpDispatcher(750);
            SaveContentPng1080P(mainWin, Path.Combine(outputDir, "Store_Screenshot_1_Today_Light.png"), logicalW, logicalH);

            if (mainWin.FindName("NavHistoryRadio") is System.Windows.Controls.RadioButton navHistory)
            {
                navHistory.IsChecked = true;
                PumpDispatcher(750);
                SaveContentPng1080P(mainWin, Path.Combine(outputDir, "Store_Screenshot_2_History_Light.png"), logicalW, logicalH);
            }

            if (mainWin.FindName("NavSettingsRadio") is System.Windows.Controls.RadioButton navSettings)
            {
                navSettings.IsChecked = true;
                if (mainWin.FindName("Folder1080TextBox") is System.Windows.Controls.TextBox s1080) s1080.Text = demo1080;
                if (mainWin.FindName("Folder4KTextBox") is System.Windows.Controls.TextBox s4K) s4K.Text = demo4K;
                PumpDispatcher(350);
                SaveContentPng1080P(mainWin, Path.Combine(outputDir, "Store_Screenshot_3_Settings_Light.png"), logicalW, logicalH);

                // Scroll down to showcase Section 4 Cleanup & Store-compliant Section 5 About & Privacy Policy
                var settingsScroll = FindDescendant<ScrollViewer>(mainWin.FindName("SettingsPage") as DependencyObject);
                if (settingsScroll is not null)
                {
                    settingsScroll.ScrollToBottom();
                    PumpDispatcher(350);
                    SaveContentPng1080P(mainWin, Path.Combine(outputDir, "Store_Screenshot_4_About_Privacy.png"), logicalW, logicalH);
                    settingsScroll.ScrollToTop();
                }

                // Switch to Dark Theme for Night screenshot
                if (mainWin.FindName("ThemeDarkRadio") is System.Windows.Controls.RadioButton darkRadio)
                {
                    darkRadio.IsChecked = true;
                    PumpDispatcher(350);
                    SaveContentPng1080P(mainWin, Path.Combine(outputDir, "Store_Screenshot_5_Settings_Dark.png"), logicalW, logicalH);
                }
            }

            mainWin.Close();
        }
        finally
        {
            try { Directory.Delete(tempDir, recursive: true); } catch { }
        }
    }

    private static T? FindDescendant<T>(DependencyObject? root) where T : DependencyObject
    {
        if (root is null) return null;
        int count = VisualTreeHelper.GetChildrenCount(root);
        for (int i = 0; i < count; i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            if (child is T match) return match;
            var nested = FindDescendant<T>(child);
            if (nested is not null) return nested;
        }
        return null;
    }

    private static void SaveContentPng1080P(Window win, string path, int logicalW, int logicalH)
    {
        var content = (FrameworkElement)win.Content;
        content.Measure(new System.Windows.Size(logicalW, logicalH));
        content.Arrange(new Rect(0, 0, logicalW, logicalH));
        content.UpdateLayout();

        const double scale = 1.5; // 1280*1.5 = 1920, 720*1.5 = 1080
        var rtb = new RenderTargetBitmap(
            (int)Math.Round(logicalW * scale),
            (int)Math.Round(logicalH * scale),
            96.0 * scale,
            96.0 * scale,
            PixelFormats.Pbgra32);
        rtb.Render(content);

        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(rtb));
        using var fs = File.Create(path);
        encoder.Save(fs);
    }

    private static void PumpDispatcher(int ms)
    {
        var frame = new DispatcherFrame();
        var timer = new DispatcherTimer(DispatcherPriority.Background) { Interval = TimeSpan.FromMilliseconds(ms) };
        timer.Tick += (_, _) => { timer.Stop(); frame.Continue = false; };
        timer.Start();
        Dispatcher.PushFrame(frame);
    }

    private static void CreateScenicImage(string path, int variant)
    {
        using var bmp = new System.Drawing.Bitmap(1920, 1080);
        using var g = System.Drawing.Graphics.FromImage(bmp);
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;

        var topColor = variant switch
        {
            0 => System.Drawing.Color.FromArgb(14, 116, 178),
            1 => System.Drawing.Color.FromArgb(20, 56, 112),
            _ => System.Drawing.Color.FromArgb(8, 28, 52)
        };
        var bottomColor = variant switch
        {
            0 => System.Drawing.Color.FromArgb(250, 214, 137),
            1 => System.Drawing.Color.FromArgb(245, 178, 112),
            _ => System.Drawing.Color.FromArgb(16, 185, 129)
        };

        using var sky = new System.Drawing.Drawing2D.LinearGradientBrush(
            new System.Drawing.Point(0, 0),
            new System.Drawing.Point(0, 1080),
            topColor,
            bottomColor);
        g.FillRectangle(sky, 0, 0, 1920, 1080);

        if (variant != 2)
        {
            using var sun = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(235, 255, 226, 130));
            g.FillEllipse(sun, 1280, 180, 170, 170);
        }

        using var silhouette = new System.Drawing.SolidBrush(variant == 0
            ? System.Drawing.Color.FromArgb(2, 102, 158)
            : System.Drawing.Color.FromArgb(20, 34, 62));
        g.FillPolygon(silhouette, new System.Drawing.Point[]
        {
            new(0, 1080), new(420, 650), new(940, 830), new(1440, 570), new(1920, 860), new(1920, 1080)
        });
        bmp.Save(path, System.Drawing.Imaging.ImageFormat.Jpeg);
    }
}
