using System.IO;
using System.Reflection;
using DailyWallpaperForBing.Models;
using DailyWallpaperForBing.Services;

Console.WriteLine("=== Running Daily Wallpaper for Bing (Store Edition v1.0.0) Automated Tests ===");

int passed = 0;
int failed = 0;

void Check(bool condition, string name)
{
    if (condition)
    {
        passed++;
        Console.WriteLine($"  [PASS] {name}");
    }
    else
    {
        failed++;
        Console.Error.WriteLine($"  [FAIL] {name}");
    }
}

// 1. Store Branding & Compliance Checks (No External Self-Updater, Valid Privacy URL)
Check(AppInfo.DisplayName == "Daily Wallpaper for Bing", "App display name is Store-compliant 'Daily Wallpaper for Bing'");
Check(AppInfo.PrivacyPolicyUrl.EndsWith("/PRIVACY.md", StringComparison.Ordinal), "Privacy Policy URL is configured");
var asmTypes = typeof(AppInfo).Assembly.GetTypes().Select(t => t.Name).ToList();
Check(!asmTypes.Contains("UpdateCheckService"), "External self-update service removed per Microsoft Store policy");

// 2. Default Settings & Folder Structure
var settings = new AppSettings();
settings.Normalize();
Check(settings.Folder1080P.Contains("DailyWallpaperForBing") && settings.Folder4K.Contains("DailyWallpaperForBing"),
    "Default 1080P & 4K folders target Pictures\\DailyWallpaperForBing");
Check(settings.StartupDelayFetchEnabled && settings.StartupDelayMinutes == 1 && settings.FormattedScheduleTime == "08:00",
    "Startup 1-min delay and 08:00 daily schedule defaults verified");

// 3. 5-Language Packs + Store Disclaimer & Privacy Policy Keys
string[] requiredKeys =
[
    "Loc_SecGeneralTitle",
    "Loc_SecScheduleTitle",
    "Loc_SecDownloadTitle",
    "Loc_SecCleanupTitle",
    "Loc_SecAboutTitle",
    "Loc_BtnPrivacyPolicy",
    "Loc_AboutStoreNote",
    "Loc_AboutDisclaimer",
    "Loc_BtnOpenStartupSettings"
];
foreach (var lang in new[] { "zh-CN", "zh-TW", "en-US", "ja-JP", "ko-KR" })
{
    LocalizationService.ApplyLanguage(lang);
    bool allResolved = requiredKeys.All(k => LocalizationService.Get(k) != k);
    Check(allResolved, $"Language pack '{lang}' resolves all Store UI & Privacy/Disclaimer keys");
}

// Pure English regions in en-US
LocalizationService.ApplyLanguage("en-US");
Check(RegionOption.SupportedRegions.All(r => !BingApiService.ContainsCjkOrKanaOrHangul(r.ToString())),
    "en-US region list contains 100% pure English");

// 4. Bing JSON Parser & ROW 'Info' Stripping + Traditional Chinese Conversion
const string sampleJson = """
{"images":[{"enddate":"20261210","urlbase":"/th?id=OHR.SunnyBeach_ROW8899","copyright":"Tropical Palm Beach at Sunrise (© Getty Images)","title":"Info"}]}
""";
var parsed = BingApiService.ParseArchiveJsonList(sampleJson, "https://www.bing.com", "ko-KR");
Check(parsed.Count == 1 && parsed[0].Title == "Tropical Palm Beach at Sunrise" && parsed[0].ExtractAssetKey() == "OHR.SunnyBeach",
    "Bing JSON parser strips ROW 'Info' placeholder and extracts asset key");

var trad = ChineseScriptConverter.ToTraditional("北极光下白雪覆盖的森林公园");
Check(trad.Contains('極') && trad.Contains('蓋') && trad.Contains('園'),
    $"Windows native Simplified-to-Traditional conversion works: {trad}");

// 5. Schedule Evaluation & Retention Cleanup Protecting Active Wallpaper
var schedTest = new AppSettings { DailyScheduleEnabled = true, UpdateHour = 8, UpdateMinute = 0, Region = "zh-CN" };
Check(!WallpaperCoordinatorService.ShouldRunScheduledUpdate(schedTest, new DateTime(2026, 12, 10, 7, 59, 0)),
    "Daily schedule does not trigger before scheduled time");
Check(WallpaperCoordinatorService.ShouldRunScheduledUpdate(schedTest, new DateTime(2026, 12, 10, 8, 0, 5)),
    "Daily schedule triggers once target time is reached");

var tempDir = Path.Combine(Path.GetTempPath(), "DailyWallpaperStoreTest_" + Guid.NewGuid().ToString("N")[..8]);
Directory.CreateDirectory(tempDir);
try
{
    var oldExpired = Path.Combine(tempDir, "2026-10-01_Old_zh-CN_4K.jpg");
    var oldProtected = Path.Combine(tempDir, "2026-10-02_Active_zh-CN_4K.jpg");
    var recent = Path.Combine(tempDir, "2026-12-09_Recent_zh-CN_4K.jpg");
    File.WriteAllBytes(oldExpired, new byte[5000]);
    File.WriteAllBytes(oldProtected, new byte[5000]);
    File.WriteAllBytes(recent, new byte[5000]);

    var res = CleanupService.ExecuteCleanupForRetention([tempDir], 30, oldProtected, new DateTime(2026, 12, 10));
    Check(res.DeletedFilesCount == 1 && !File.Exists(oldExpired) && File.Exists(oldProtected) && File.Exists(recent),
        "Cleanup deletes expired wallpaper while protecting active desktop wallpaper");
}
finally
{
    try { Directory.Delete(tempDir, recursive: true); } catch { }
}

Console.WriteLine($"=== Results: {passed} passed, {failed} failed ===");
return failed == 0 ? 0 : 1;
