// swift-tools-version: 5.9
import PackageDescription

let package = Package(
    name: "DailyWallpaperForBing",
    platforms: [
        .macOS(.v13)
    ],
    products: [
        .executable(name: "DailyWallpaperForBing", targets: ["DailyWallpaperForBing"])
    ],
    targets: [
        .executableTarget(
            name: "DailyWallpaperForBing",
            path: "Sources/DailyWallpaperForBing"
        )
    ]
)
