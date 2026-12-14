# MatchMatch

**A game about remembering things, which I ironically forgot I had written.**

Originally released to Google Play on July 17, 2019, MatchMatch was a simple memory game written in C# using Xamarin.Android. Seven years later, it has been dragged out of the GitHub attic, dusted off, and persuaded to run on .NET 10.

Apparently the code remembered how to play better than I remembered where I put it.

[Download the latest Android release](https://github.com/ARMoir/MatchMatch/releases/latest) · [Original 2019 edition](https://github.com/ARMoir/MatchMatch/tree/archive/pre-ai) · [Build history](https://github.com/ARMoir/MatchMatch/actions)

## The game

Fifty tiles. Twenty-five pairs. One increasingly questionable memory.

- **Mahjong:** for when remembering ordinary shapes isn't difficult enough.
- **Emoji:** finally, a productive use for staring at tiny faces.
- **Cards:** the familiar choice for anyone who has forgotten where they left the other ace.
- A timer, match counter and best time to provide objective evidence of your cognitive decline.
- A New Game button, because surely the next attempt will go better.

No accounts, no ads, no daily login rewards. Just you and the consequences of your own short-term memory.

## Actual screenshots from 2019

These are the original screenshots, not a modern recreation. The pixels have aged surprisingly well.

| | | |
| --- | --- | --- |
| ![Original screenshot 1](Screen1.png) | ![Original screenshot 2](Screen2.png) | ![Original screenshot 3](Screen3.png) |

[More original screenshots](Screen4.png) · [Screenshot 5](Screen5.png)

## The archaeology

The last original commit was **1.9.7.17 Release to Play**. The original pre-AI C# source and layouts (with unverified font files and the old APK removed) live on the [archive/pre-ai branch](https://github.com/ARMoir/MatchMatch/tree/archive/pre-ai).

The original `MainActivity.cs` is nearly 3,000 lines long. There are fifty tiles, fifty sets of state variables, and enough individually named controls to make a modern software architect reach for a diagram.

Could this have been written with arrays, loops and a few reusable methods? Certainly. Was it? Absolutely not. Did it ship? **Yes.**

The original procedural game logic remains largely intact. Modernization is a restoration, not an excuse to rewrite history or introduce seventeen layers of abstraction between a finger and a tile.

## The 2026 restoration

| | |
| --- | --- |
| Original framework | Xamarin.Android |
| Modern framework | Native .NET 10 for Android |
| Target | Android 16 (API 36) |
| Minimum | Android 7.0 (API 24) |
| Version | 2.0.0 |
| Package ID | `com.matchmatch.matchmatch` |
| Architectures | ARM64, ARM32, x64 |
| Third-party NuGet dependencies | Zero |
| Ads | Gone. You're welcome. |

The old Xamarin.Forms, Essentials and AdMob dependencies have been removed or replaced with native Android APIs. The original layouts, themes, matching rules, scoring and timer are retained. The original fonts have been replaced by bundled, unmodified Noto Sans Symbols 2 and monochrome Noto Emoji, both SIL Open Font License 1.1. Their upstream license files are included in the APK. The original Unicode tile values are unchanged; glyph shapes and sizes can differ.

The old fonts and APK have been removed from both branch tips. A targeted history cleanup is configured to remove these files from reachable branches and tags; verify its completion before public distribution. Old commit hashes, caches or external clones may still retain copies, so the repository remains private pending verification.

## Install

Download `MatchMatch.apk` from the [latest GitHub release](https://github.com/ARMoir/MatchMatch/releases/latest). Authorized GitHub access is required while the repository is private. The [Actions build artifacts](https://github.com/ARMoir/MatchMatch/actions) are an alternative.

The 2019 Play Store installation and CI builds may use different signing keys. Android will not update an app signed by another key. Back up any important data before uninstalling an older build; uninstalling erases local game data. A persistent signing key can be configured using the Android signing secrets in the workflow.

## Build it yourself

Install the .NET 10 SDK, JDK 21 and Android API 36 SDK.

```sh
dotnet workload install android
dotnet build MatchMatch/MatchMatch.csproj -t:InstallAndroidDependencies -p:AcceptAndroidSdkLicenses=True
dotnet publish MatchMatch/MatchMatch.csproj -c Release -f net10.0-android
```

Find the signed APK in the publish output and install with `adb install -r path/to/signed.apk`.

## Rolling releases

Like ASCIIPoker, each successful master build produces a signed APK and `SHA256SUMS`. CI creates a versioned draft, verifies uploaded assets byte-for-byte, promotes it to the latest full release, verifies normal downloads and only then prunes previous automated releases and their tags. Manual releases and the original archive are preserved.

One current release. No museum of abandoned APKs in the Releases tab. That is what the archive branch is for.

## Known limitations

The first .NET 10 CI build and APK signature check passed before the new fonts were introduced. CI now checks coverage of every original tile code point. Device gameplay validation is still outstanding: test all three themes, glyph rendering, all 25 pairs, mismatch delay, New Game, timer, best score, About and Exit, portrait/landscape, and system-bar insets on supported Android versions.

The modern build is ad-free and uses CI test signing unless a persistent key is configured. The app is restored, but no claims of perfect compatibility are made.

## License

Original code is MIT licensed; see [LICENSE](LICENSE) and [third-party notices](THIRD_PARTY_NOTICES.md) for exclusions and asset provenance.

Created by Alex Moir, before AI was writing Android apps for him.

*If you forget everything else about this repository, at least remember to match the tiles.*
