# MatchMatch

A simple memory game with multiple themes, originally released to Google Play on July 17, 2019 (version 1.9.7.17).

- [Original 2019 source and APK (archive/pre-ai)](https://github.com/ARMoir/MatchMatch/tree/archive/pre-ai)
- [Latest Android release](https://github.com/ARMoir/MatchMatch/releases/latest)
- [Build history](https://github.com/ARMoir/MatchMatch/actions)

## Modern edition

The master branch targets .NET 10 for Android (API 36, minimum API 24) using native Android views and the original procedural game code. No MAUI or Xamarin packages are required. The 50 tiles, themes, matching rules, scoring and timer are retained. The original package ID is unchanged.

The obsolete AdMob SDK and banners are removed; this preview is ad-free. The old font assets are not included in modern builds because redistribution rights are unverified. Android's system font and fallback glyphs replace them; some symbols may look different. The historical APK and fonts remain in the private archive/history and must be reviewed before any public repository distribution.

## Build

Install .NET SDK 10, JDK 21, and the Android SDK (API 36):

```sh
dotnet workload install android
dotnet build MatchMatch/MatchMatch.csproj -t:InstallAndroidDependencies -p:AcceptAndroidSdkLicenses=True
dotnet publish MatchMatch/MatchMatch.csproj -c Release -f net10.0-android
```

Install the signed APK from the output with `adb install -r path/to/signed.apk`. Without the original Google Play signing key, Android will not accept an update over the 2019 installation; back up any data before uninstalling. Rolling CI releases use a build-specific debug key unless a persistent signing key is configured; upgrades across releases may require uninstalling.

## Rolling GitHub releases

Like ASCIIPoker, each successful master build stages a new versioned draft, uploads the APK and SHA256SUMS, verifies downloaded assets byte-for-byte, promotes the draft to a full latest release, verifies normal release downloads, then removes only previous automated releases and their tags. The initial `rolling` prerelease is removed only after its verified replacement is published. Manual releases and the original archive branch remain untouched. The latest release URL stays constant.

## Verification checklist

Build and install; launch on API 24+ and API 35/36; exercise each theme, 25 matching pairs, mismatch delay, new game, timer, high score, About and Exit, portrait/landscape, and system-bar insets. Check glyph coverage on actual devices. No claim of device validation until tested.

Original screenshots remain in the repository. See [license and notices](THIRD_PARTY_NOTICES.md).
