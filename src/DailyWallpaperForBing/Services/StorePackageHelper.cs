using System.Runtime.InteropServices;

namespace DailyWallpaperForBing.Services;

public static class StorePackageHelper
{
    private const int APPMODEL_ERROR_NO_PACKAGE = 15700;

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = false)]
    private static extern int GetCurrentPackageFullName(ref int packageFullNameLength, char[]? packageFullName);

    public static bool IsRunningAsMsixPackage()
    {
        try
        {
            int length = 0;
            int result = GetCurrentPackageFullName(ref length, null);
            return result != APPMODEL_ERROR_NO_PACKAGE && length > 0;
        }
        catch
        {
            return false;
        }
    }
}
