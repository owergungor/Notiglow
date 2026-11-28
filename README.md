<div align="center">
  <img src="docs/notiglow-logo-1080.png" alt="NotiGlow Logo" width="96" height="96" />
  <h1>NotiGlow v5.1</h1>
  <p><strong>Ambient fullscreen edge glow notifications for Windows 10 &amp; 11 — powered by WinUI 3 and a native Rust background worker.</strong></p>
  <p>
    <img src="https://img.shields.io/badge/Version-5.1-9B7BFF?style=flat" alt="Version 5.1" />
    <img src="https://img.shields.io/badge/Worker-Rust-38BDF8?style=flat&logo=rust&logoColor=white" alt="Rust Worker" />
    <img src="https://img.shields.io/badge/UI-WinUI%203-0067C0?style=flat&logo=windows11&logoColor=white" alt="WinUI 3" />
    <img src="https://img.shields.io/badge/Windows-10%20%7C%2011-0067C0?style=flat&logo=windows11&logoColor=white" alt="Windows 10 / 11" />
    <img src="https://img.shields.io/badge/License-MIT-6D28D9?style=flat" alt="MIT License" />
  </p>
  <p>
    <a href="https://github.com/owergungor/Notiglow/releases/tag/v5.1">
      <img src="https://img.shields.io/badge/Download-NotiGlow%20v5.1-06B6D4?style=for-the-badge&logo=github&logoColor=white" alt="Download NotiGlow v5.1" height="36" />
    </a>
    <a href="https://owergungor.github.io/Notiglow/">
      <img src="https://img.shields.io/badge/Website-NotiGlow%20Pages-4F46E5?style=for-the-badge&logo=googlechrome&logoColor=white" alt="Visit NotiGlow Website" height="36" />
    </a>
  </p>
  <p>
    <a href="#preview">Preview</a> ·
    <a href="#whats-new-in-v51">What's New</a> ·
    <a href="#key-features">Features</a> ·
    <a href="#download--installation">Download</a> ·
    <a href="#sha256-verification">SHA256</a> ·
    <a href="#building-from-source">Build</a>
  </p>
</div>

---

## Overview

**NotiGlow** listens to incoming Windows notifications locally and illuminates your display perimeter with smooth, customizable edge glow animations — keeping you informed during games, videos, or focused work without intrusive popups.

Built on a **WinUI 3 + Rust hybrid architecture**, NotiGlow pairs a native Windows 11 Fluent Design settings application (`NotiGlow.exe`) with an ultra-lightweight Rust background worker (`NotiGlow_Background.exe`) that remains resident in the system tray (`Notiglow`) after you close the settings window.

---

## Preview

<div align="center">
  <img src="docs/images/v5.1/appearance.png" alt="NotiGlow v5.1 Appearance & 14-Color Spectrum Palette" width="840" />
  <p><em>Redesigned Appearance tab featuring the 14-color single-row spectrum palette, RGB Spectrum, and Custom HEX picker.</em></p>
  <br />
  <img src="docs/images/v5.1/applications.png" alt="NotiGlow v5.1 Tracked Applications" width="840" />
  <p><em>Per-app notification profiles with balanced random glow style assignment and instant profile editing.</em></p>
  <br />
  <img src="docs/images/v5.1/gaming.png" alt="NotiGlow v5.1 Gaming Mode" width="840" />
  <p><em>Smart Gaming Mode with automatic game detection and per-game glow overrides.</em></p>
</div>

---

## What's New in v5.1

- **Four-Strip Edge Glow Overlay (`glow.rs`):** Renders edge-only modes (`Pulse`, `Ambient`, `Sweep`, `Comet`, `RGB Spectrum`, and `ReduceMotion`) on four non-overlapping edge surfaces instead of a full-screen bitmap, reducing measured full-worker `Comet` mid-animation Private Working Set from `18.95 MB` to **`5.96–6.04 MB`** (`-68.5%` on a `2560×1600` display). `Ripple` retains full-screen rendering so its center-expanding circular shockwave is never clipped.
- **Batched IPC & Lower Idle Overhead:** Consolidates UI/worker polling into a single `POLL_EVENTS` command with adaptive idle backoff (`-83.1%` `.NET` idle allocation rate, `-89.0%` ThreadPool work items) and incremental WinRT notification polling (`-60.2%` Rust worker idle CPU). When the UI window is closed, `NotiGlow_Background.exe` runs at **`~2.7–3.3 MB`** Private Working Set.
- **WinUI Startup Memory Optimizations:** Added physical `48×48` decode sizing for the title bar logo (`MainWindow.xaml`), `Lazy<Dictionary>` language loading (`LocalizationService.cs`), and eliminated duplicate startup backdrop/geometry allocations (`MainWindow.xaml.cs`).
- **Redesigned Appearance & 14-Color Spectrum Palette:** Moved **Accent Color** to the top of the Appearance tab with a Fluent Paintbrush header icon and a clean single-row, 14-color chromatic spectrum (`Red → Orange-Red → Orange → Amber → Yellow → Yellow-Green → Green → Turquoise → Blue → Indigo → Purple → Fuchsia → Pink → White`) alongside **RGB** and **Custom HEX** controls.
- **Applications Second-Edit Fix & Balanced Random Style Distribution:** Fixed a WinUI 3 `x:Load="False"` lifecycle bug where editing a second app in Applications (or Gaming) failed after saving the first (`UnloadObject(editor)` now properly resets the deferred control). Added `GlowStyleDistributor` to assign balanced, persistent random glow styles to newly detected apps without altering manual/existing profiles.
- **Dedicated System Tray Icon & Display Name:** Added `Assets/NotiGlowTray.ico` (`16×16` and `32×32` 32-bit RGBA variants) and unified the Windows system tray tooltip to **`Notiglow`** across both the Rust worker and C# fallback.

---

## Key Features

- **Six Glow Modes:** **Pulse**, **Ambient**, **Sweep** (two-layer bloom), **Comet** (two-layer bloom), **Ripple**, and **RGB Spectrum** with configurable duration (`500 ms`–`15 s`), intensity (`10%`–`100%`), thickness, bloom size (`0 px`–`256 px`), and corner radius (`0 px`–`48 px`).
- **14-Color Accent Palette + RGB & Custom HEX:** Equal-sized single-row swatch strip with horizontal scroll on narrow windows, high-contrast selection checkmarks, dynamic RGB mode, and full HSV/HEX custom picker.
- **Rust Background Worker Architecture:** `NotiGlow_Background.exe` manages the system tray (`Notiglow`), Windows notification listener, game detection, and four-strip Glow rendering independently of the WinUI 3 settings window, with automatic Explorer-restart and crash recovery.
- **Applications & Gaming Mode:** Auto-scans installed desktop apps and PC games (Steam, Epic Games, Xbox App / Microsoft Store, and manual `.exe` paths), assigns balanced persistent styles to newly discovered apps, and applies in-game rules (Glow During Games, Reduce Intensity/Duration, High Priority Only, and per-game overrides).
- **Multi-Monitor & Burst Control:** Supports Active Monitor, Primary Monitor, or All Monitors with per-monitor DPI scaling, plus Restart, Extend, Queue, or Ignore burst handling.
- **Native Windows 11 Fluent UI:** Acrylic, Mica, and Mica Alt backdrops, System/Light/Dark themes, Reduce Motion / OLED Mode accessibility, and 5 languages (`en-US`, `es-ES`, `fr-FR`, `de-DE`, `tr-TR`).

---

## Download & Installation

<p align="center">
  <a href="https://github.com/owergungor/Notiglow/releases/latest">
    <img src="docs/images/download/download-from-github.png" alt="Download NotiGlow from GitHub Releases" height="56" />
  </a>
  &nbsp;&nbsp;
  <a href="https://apps.microsoft.com/detail/9P9L33HG5V64">
    <img src="docs/images/download/download-from-ms.png" alt="Download NotiGlow from the Microsoft Store" height="56" />
  </a>
</p>

| Package | Architecture | Size | Notes |
| --- | --- | ---: | --- |
| [**NotiGlow-Setup-v5.1.exe**](https://github.com/owergungor/Notiglow/releases/download/v5.1/NotiGlow-Setup-v5.1.exe) | `x64` | `54.63 MiB` | **Recommended** Windows installer (self-contained) |
| [**NotiGlow_5.1_win-x64.zip**](https://github.com/owergungor/Notiglow/releases/download/v5.1/NotiGlow_5.1_win-x64.zip) | `x64` | `77.41 MiB` | Portable archive (keep `NotiGlow.exe` and `NotiGlow_Background.exe` together) |
| [**NotiGlow-v5.1-x64.msix**](https://github.com/owergungor/Notiglow/releases/download/v5.1/NotiGlow-v5.1-x64.msix) | `x64` | `79.20 MiB` | Self-signed MSIX package |
| [**SHA256.txt**](https://github.com/owergungor/Notiglow/releases/download/v5.1/SHA256.txt) | — | — | Checksum manifest on [v5.1 Release](https://github.com/owergungor/Notiglow/releases/tag/v5.1) |

- **Clean Install:** Run `NotiGlow-Setup-v5.1.exe` (or extract the portable ZIP and launch `NotiGlow.exe`), then grant Windows Notification Listener access when prompted.
- **Upgrading from v4.x or v5.0:** Running the v5.1 installer updates in place and automatically recycles the background worker to `v5.1.0`. Existing `%AppData%\NotiGlow\settings.json` and `profiles.json` are preserved across upgrades and uninstalls.
- **Optional Legacy Fallback:** To switch back to C# background services, set `"UseRustBackgroundWorker": false` in `%AppData%\NotiGlow\settings.json`.

### SHA256 Verification

Verify downloaded files in PowerShell with `Get-FileHash <file> -Algorithm SHA256`:

```text
9A6335236EB9C11589F2704DDF5BE321AA54DAAEA6D86095B5BEB3C14406A57C  NotiGlow-Setup-v5.1.exe
24775F2DBF33BB23B9F442B6802870E12414B12F707AE82BFE63162D14EAC7C3  NotiGlow_5.1_win-x64.zip
61BC64ADC11E1D89C0F396BF9C886CCD22604AF13D8AD2CFE00AB59BFD8D2E0B  NotiGlow-v5.1-x64.msix
```

---

## System Requirements

- **OS:** Windows 10 (version 1809 / build `17763` or newer) or Windows 11
- **Architecture:** 64-bit (`x64`)
- **Permissions:** Windows Notification Listener access (`UserNotificationListener`)
- **Runtimes:** None required — self-contained packages bundle `.NET 9.0`, `Windows App SDK 1.6`, and `NotiGlow_Background.exe`

---

## Test Results (v5.1 Release x64)

- **Rust Background Worker (`cargo test`):** **22 / 22 passed** (`0` failed) — covers four-strip geometry, all 6 glow modes, IPC batching, game detection, notification state transitions, tray tooltip (`Notiglow`), and `16×16`/`32×32` tray icon RGBA loading.
- **C# Test Suite (`dotnet test -c Release`):** **433 passed, 0 failed, 1 skipped** (`434` total; the 1 skipped test requires interactive desktop toast injection) — covers settings migration, profile matching, `GlowStyleDistributor`, Applications edit lifecycle, `AppearanceView`/`ColorPickerControl`, and C# fallback `TrayService`.

---

## Building from Source

**Prerequisites:** Windows 10/11 (`x64`), [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0), [Rust (`rustup` / `cargo`)](https://rustup.rs/), Windows 10/11 SDK (`10.0.19041.0+`), and optionally [Inno Setup 6](https://jrsoftware.org/isinfo.php).

```powershell
git clone https://github.com/owergungor/Notiglow.git
cd Notiglow

# Test and build the native Rust background worker
cargo test --manifest-path native/NotiGlow.Background/Cargo.toml
cargo build --release --manifest-path native/NotiGlow.Background/Cargo.toml

# Run C# tests and publish self-contained WinUI 3 Release x64
dotnet test NotiGlow.Tests/NotiGlow.Tests.csproj -c Release
dotnet publish NotiGlow.csproj -c Release -r win-x64 --self-contained true
```

---

## Known Limitations

- **Self-Signed MSIX Sideloading:** `NotiGlow-v5.1-x64.msix` is signed with a self-signed publisher certificate (`CN=2F9A5694-FADC-405A-AF51-BB9269D3FFF1`). Direct sideloading requires trusting the certificate locally; use `NotiGlow-Setup-v5.1.exe` or `NotiGlow_5.1_win-x64.zip` for standard installation.
- **Ripple Mode Memory Profile:** While edge-only modes use the four-strip overlay architecture (`~6 MB` Private WS), non-`ReduceMotion` `Ripple` intentionally retains a full-screen surface so its center-expanding radial wave is never clipped.
- **Multi-Monitor Physical Validation:** Multi-monitor negative coordinate and per-monitor DPI math are verified via unit tests; single-monitor physical benchmarks were measured on `2560×1600 @ 150% DPI`.

---

## Privacy, License & Contributing

- **Privacy:** All notification metadata, settings, and profiles stay strictly local on your device — zero telemetry, analytics, ads, or accounts. Read the [Privacy Policy](https://owergungor.github.io/Notiglow/privacy-policy.html).
- **Changelog:** See [CHANGELOG.md](CHANGELOG.md) for the complete version history (including v5.0 and earlier releases).
- **License:** Distributed under the [MIT License](LICENSE).
- **Contributing:** Contributions are welcome. See [CONTRIBUTING.md](CONTRIBUTING.md) and open an issue or pull request on [GitHub Issues](https://github.com/owergungor/Notiglow/issues).

<div align="center">
  <sub>NotiGlow v5.1 · <a href="https://owergungor.github.io/Notiglow/">Website</a> · <a href="https://github.com/owergungor/Notiglow/releases/tag/v5.1">Releases</a> · <a href="https://owergungor.github.io/Notiglow/privacy-policy.html">Privacy Policy</a> · <a href="LICENSE">MIT License</a></sub>
</div>
