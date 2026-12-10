#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPO_ROOT="$(cd "${SCRIPT_DIR}/.." && pwd)"
VERSION_STR="${1:-1.0.0}"
CLEAN_VERSION="${VERSION_STR#v}"

DIST_DIR="${REPO_ROOT}/dist"
WORK_DIR="${SCRIPT_DIR}/.mas_work"

rm -rf "${WORK_DIR}"
mkdir -p "${DIST_DIR}" "${WORK_DIR}"

echo "=== [1/4] Generating AppIcon.icns from image/LOGO_Daily Wallpaper for Bing.png ==="
ICONSET_DIR="${WORK_DIR}/AppIcon.iconset"
mkdir -p "${ICONSET_DIR}"

SRC_LOGO="${REPO_ROOT}/image/LOGO_Daily Wallpaper for Bing.png"
if [[ ! -f "${SRC_LOGO}" ]]; then
    SRC_LOGO="${REPO_ROOT}/assets/logo.png"
fi

for size in 16 32 128 256 512; do
    sips -z "${size}" "${size}" "${SRC_LOGO}" --out "${ICONSET_DIR}/icon_${size}x${size}.png" >/dev/null
    double=$((size * 2))
    sips -z "${double}" "${double}" "${SRC_LOGO}" --out "${ICONSET_DIR}/icon_${size}x${size}@2x.png" >/dev/null
done

ICNS_PATH="${WORK_DIR}/AppIcon.icns"
iconutil -c icns "${ICONSET_DIR}" -o "${ICNS_PATH}"

echo "=== [2/4] Building x86_64 & arm64 Release binaries ==="
pushd "${SCRIPT_DIR}" >/dev/null
swift build -c release --arch x86_64
swift build -c release --arch arm64
popd >/dev/null

BIN_X64="$(find "${SCRIPT_DIR}/.build" -path "*x86_64*/release/DailyWallpaperForBing" -type f | head -n 1)"
BIN_ARM="$(find "${SCRIPT_DIR}/.build" -path "*arm64*/release/DailyWallpaperForBing" -type f | head -n 1)"

echo "=== [3/4] Creating Universal (arm64 + x86_64) App Bundle & Running Self-Test ==="
APP_BUNDLE="${DIST_DIR}/Daily Wallpaper for Bing.app"
rm -rf "${APP_BUNDLE}"
mkdir -p "${APP_BUNDLE}/Contents/MacOS" "${APP_BUNDLE}/Contents/Resources"

lipo -create "${BIN_X64}" "${BIN_ARM}" -output "${APP_BUNDLE}/Contents/MacOS/DailyWallpaperForBing"
chmod +x "${APP_BUNDLE}/Contents/MacOS/DailyWallpaperForBing"
lipo -info "${APP_BUNDLE}/Contents/MacOS/DailyWallpaperForBing"

"${APP_BUNDLE}/Contents/MacOS/DailyWallpaperForBing" --self-test

sed "s/<string>1.0.0<\/string>/<string>${CLEAN_VERSION}<\/string>/g" "${SCRIPT_DIR}/Info.plist" > "${APP_BUNDLE}/Contents/Info.plist"
cp "${ICNS_PATH}" "${APP_BUNDLE}/Contents/Resources/AppIcon.icns"
cp "${REPO_ROOT}/assets/logo.png" "${APP_BUNDLE}/Contents/Resources/logo.png"
cp "${SCRIPT_DIR}/DailyWallpaperForBing.entitlements" "${WORK_DIR}/DailyWallpaperForBing.entitlements"

# Ad-hoc sign locally; for Mac App Store upload, re-sign with '3rd Party Mac Developer Application' & productbuild
codesign --force --deep --sign - "${APP_BUNDLE}"

echo "=== [4/4] Packaging Universal App Archive ==="
ZIP_OUT="${DIST_DIR}/DailyWallpaperForBing_v${CLEAN_VERSION}_macos_universal_app.zip"
rm -f "${ZIP_OUT}"
ditto -c -k --sequesterRsrc --keepParent "${APP_BUNDLE}" "${ZIP_OUT}"

rm -rf "${WORK_DIR}"
ls -lh "${ZIP_OUT}"
