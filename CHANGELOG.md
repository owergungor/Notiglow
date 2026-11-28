# Changelog

## [5.1] - 2026-11-28
- **Four-Strip Edge Border Overlay (`glow.rs`)**:
  - Replaced the single full-screen `W × H × 4` DIBSection with 4 strictly non-overlapping edge strips (Top, Bottom, Left, Right) for `Pulse`, `Ambient`, `Sweep`, `Comet`, `RGB Spectrum`, and `ReduceMotion`, cutting full-worker `Comet` mid-animation Private Working Set from `18.95 MB` to **`5.96–6.04 MB`** (`-68.5%`) on a `2560×1600` display with bit-for-bit pixel parity.
  - Preserved full-screen layered rendering for non-`ReduceMotion` `Ripple` so its center-expanding circular shockwave renders without clipping.
- **IPC Batching, Rust Idle CPU & WinUI Memory Optimizations**:
  - Consolidated 4 Named Pipe event polls per `350 ms` tick into a single batched `POLL_EVENTS` command with adaptive idle backoff (`350 ms` → `1000 ms`) and zero-copy `JsonElement.Deserialize<T>()`, reducing `.NET` idle allocation rate by **`-83.1%`** (`229.9 KB/s` → `38.9 KB/s`) and ThreadPool work items by **`-89.0%`**.
  - Added incremental WinRT notification identity extraction and zero-allocation game monitor polling, reducing 45s pure-idle Rust worker CPU by **`-60.2%`** (`3,062.5 ms` → `1,218.7 ms`) and idle Private Working Set to **`~2.7–3.3 MB`** when the UI is closed.
  - Added `48×48` physical pixel decode sizing on the title bar logo (`UI/MainWindow.xaml`), `Lazy<Dictionary>` language loading (`Services/LocalizationService.cs`), cached status brushes (`UI/Views/GeneralView.xaml.cs`), and removed duplicate startup backdrop/geometry allocations (`UI/MainWindow.xaml.cs`).
- **Applications Second-Edit Bug Fix & Balanced Random Style Distribution**:
  - Fixed a WinUI 3 `x:Load="False"` lifecycle bug in `ApplicationsView` and `GamingView` where calling `XamlMarkupHelper.UnloadObject` directly left `PnlEditProfile` / `PnlEditGameOverride` non-null after saving or canceling, preventing subsequent profile edits from opening. Now calls XAML-generated `UnloadObject(editor)` with event detach and `ProfileEditorControl.ResetState()`.
  - Added `GlowStyleDistributor` (`Core/Helpers/GlowStyleDistributor.cs`) to assign balanced, persistent random glow styles (`Pulse`, `Sweep`, `Ambient`, `Comet`, `Ripple`) to newly detected apps in `ProfileService.SyncInstalledProfiles(...)` without modifying existing or manually customized profiles and while preserving `ReduceMotion` downgrades.
- **Appearance Tab Redesign & 14-Color Spectrum Palette**:
  - Moved **Accent Color** to the top of the Appearance tab, removed the redundant Live Preview panel from `AppearanceView`, and updated localized `Appearance.ColorSection` titles across all 5 languages.
  - Redesigned `ColorPickerControl` with a Fluent Paintbrush header icon (`&#xE771;`), single-row 14-color chromatic spectrum (`#DC2626` → `#FFFFFF`) with horizontal overflow scroll, high-contrast selection checkmarks, and preserved **RGB** and **Custom HEX** pickers.
- **Dedicated System Tray Icon & Display Name**:
  - Added `Assets/NotiGlowTray.ico` (`16×16` and `32×32` 32-bit RGBA variants) and standardized the system tray tooltip to **`Notiglow`** (and menu item to **`Open Notiglow`**) in both the Rust background worker and C# `TrayService` fallback.
- **Verification**:
  - Rust unit tests: **22 / 22 passed**; C# test suite: **433 passed, 0 failed, 1 skipped**.

## [5.0] - 2026-11-26
- **Rust Background Worker Architecture Now Default**:
  - `UseRustBackgroundWorker`, `UseRustGameDetection`, and `UseRustGlowEngine` are now enabled by default (`true`) for fresh installations and automatically migrated from v4.x (`SettingsSchemaVersion = 5`) while preserving all existing user settings and profiles.
  - Native Rust worker (`NotiGlow_Background.exe`, `v5.0.0`, ~3.1–3.3 MB Private Working Set when UI is closed) now serves as the primary engine for system tray, Windows notifications, Steam/Epic/Xbox/Store/Manual EXE game detection, and the 6-mode Win32 layered Glow overlay.
  - Explicit user opt-outs (`UseRustBackgroundWorker = false` after v5.0 migration) and automatic crash/unavailable fallback to legacy C# services remain fully supported.

## [4.2] - 2026-11-26
- **Memory & Startup Optimizations**:
  - Reduced idle WinUI 3 memory footprint and improved startup latency while preserving Fluent Design and localization.
- **Native Rust Background Worker Architecture (Opt-In Preview, Phases 3A–3E)**:
  - Bundled `NotiGlow_Background.exe` (~3.1–3.3 MB Private Working Set when UI is closed) alongside `NotiGlow.exe` for both unpackaged EXE and MSIX distributions.
  - Added Named Pipe IPC (`NotiGlow_IPC_v1_<sessionId>`) with current-user SID DACL, version/path upgrade recycling, crash auto-restart, and single-writer settings protection (`SettingsService`/`ProfileService` remain sole writers).
  - Implemented Rust system tray (with Explorer restart recovery), Windows notification listener with periodic permission state-machine detection, Steam/Epic/Xbox/Store/Manual EXE game detection, and Win32 layered Glow Engine (all 6 modes with two-layer Sweep/Comet bloom, BurstMode, OLED, ReduceMotion, DPI, and multi-monitor support).
  - Controlled via three independent opt-in feature flags in `settings.json` (all default to **`false`** to preserve 100% v4.x compatibility): `UseRustBackgroundWorker`, `UseRustGameDetection`, `UseRustGlowEngine`.
- **MSIX & Installer Lifecycle Hardening**:
  - Added MSIX `windows.startupTask` (`NotiGlowStartupTask`) and `windows.fullTrustProcess` (`NotiGlow_Background.exe`), plus path-scoped process stop in `NotiGlow-Setup.iss`.

## [3.3] - 2026-11-08
- **Xbox App & Microsoft Store Game Detection**:
  - Full game detection support for PC Game Pass, Xbox App, and Microsoft Store titles.
  - Manifest parsing (MicrosoftGame.config, AppxManifest.xml) and AUMID resolution.
  - Non-blocking drive index caching and launcher categorization badges.
- **Taskbar Show/Hide Control**:
  - Added "Show in Taskbar" toggle setting in General Settings.
  - Allows clean background running with only the system tray icon visible.
- **System Tray Interaction**:
  - Single left-click on the tray icon now smoothly un-minimizes, restores, and brings the main window to the foreground, even when hidden from the taskbar.
  - Added click throttling to prevent rapid event bounce.
- **Visual & UI Refinements**:
  - Enlarged application profile icons in both List (30x30) and Grid (26x26) views for optimal frame fill and clarity without clipping.
  - Default Color Theme standardized to Vercel for new installations across all theme modes (System, Light, Dark).
  - Streamlined theme modes to System, Light, and Dark, with backward-compatible legacy settings fallback.
- **Localization**:
  - Complete translations for all new features and settings in English, Spanish, French, German, and Turkish.

## [3.2] - 2026-10-28
- Added continuous left-button drag selection to the custom saturation/value color field and Hue strip.
- Safely ends color picker drags when the mouse button is released or mouse capture is lost.
- Added targeted tests for color field coordinate mapping and clamping.

## [3.1] - 2026-10-27
- Updated the Windows application icon to match the Microsoft Store artwork.
- Added alphabetical and recently added sorting for tracked applications, including direction toggling.
- Routed packaged builds to the Microsoft Store for updates and refreshed the themed tray menu.

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [2.3] - 2026-10-14

### Fixed
- **Root-Cause Startup Background Exception (`(0).(1)`)**:
  - Resolved WPF DependencyObject exception where `Storyboard.VerifyPathIsAnimatable` failed on `(Border.Background).(SolidColorBrush.Opacity)` due to null or unmerged theme brush resources.
  - Integrated `<ui:ThemesDictionary Theme="Dark" />` in `App.xaml` merged dictionaries.
  - Implemented robust, crash-proof native ScrollBar template with non-null background and direct `UIElement.Opacity` animation.
- **Application Profile Modal Visual Fixes**:
  - Replaced broken exit/close font glyph with fluent vector `Dismiss24` symbol icon.
  - Restored custom color picker & RGB rainbow spectrum option with vector icons, focusable interaction, and button press animations.
  - Styled application name and executable ID textboxes with smooth rounded corners (8 DIP).
  - Compacted closed ComboBox height (36 DIP) with `AppleSelectComboBoxStyle` and eliminated excessive vertical void before Duration.
  - Repositioned modal ScrollBar to the inner right panel boundary with proper content padding to eliminate component overlap.
- **Switch Animation & Visual Streamlining**:
  - Nullified FocusVisualStyle and root border outlines to eliminate duplicate outer lines while preserving sleek pill border geometry.
  - Removed distorting scale transforms and rapid-fire drop shadow latency in ToggleSwitch template for fluid, lag-free transitions.

### Added
- **Modern In-App Error Interface (`ErrorDialogWindow`)**:
  - Replaced Windows system message boxes with an Apple/Hero-UI-inspired dark modal dialog.
  - One-click log file location copying and collapsible sanitized technical exception details.
  - Thread-safe Dispatcher invocation, re-entrancy loop protection, and safe fallback.
  - Fully localized across all 5 supported languages (EN, ES, FR, DE, TR).

## [2.2] - 2026-10-14

### Added
- **Top-Right Non-Blocking Toast Notifications**:
  - Relocated toast notifications to the top-right corner of the application window (`VerticalAlignment="Top"`).
  - Dynamic smooth drop-down entrance from `Y = -16` to `0` (200ms cubic ease) and slide-up exit.
  - Multi-monitor / DPI-safe layout and debounced non-blocking queue.
- **Enhanced Language Selection & Flag Emojis**:
  - Added national flag emojis across all supported languages (ğŸ‡¬ğŸ‡§ English, ğŸ‡ªğŸ‡¸ EspaÃ±ol, ğŸ‡«ğŸ‡· FranÃ§ais, ğŸ‡©ğŸ‡ª Deutsch, ğŸ‡¹ğŸ‡· TÃ¼rkÃ§e) in sidebar language dropdown and General Settings view.
  - New dedicated "Application Language" setting card in General settings synchronized with global preferences.
- **Apple-Inspired Fluid Switch Animation**:
  - Re-architected `ToggleSwitch` template with dual-track architecture (`SwitchTrack` + `ActiveTrack`) with synchronized opacity crossfading.
  - Smooth thumb glide using `SnapshotAndReplace` handoff behavior to prevent clock contention and eliminate stutter during rapid clicks.
  - Apple-style thumb squish feedback on press and full Reduce Motion accessibility support.

### Changed
- **Root-Cause Dynamic Localization Engine**:
  - Eliminated UI language desynchronization / stale string caching by introducing merged dictionary replacement in `Application.Current.Resources.MergedDictionaries`.
  - Removed local UserControl resource shadowing in `AdvancedView` and `GamingView`.
  - Unified dynamic re-localization across loaded/unloaded cached views, drawer modals, monitor cards, and dropdown converters.
- **Shared Gaming Settings Model**:
  - Replaced per-game override fragmentation with a unified gaming settings model (`CommonGamingDurationMs`, `CommonGamingIntensity`, `CommonGamingGlowSize`) shared across all games.
  - Changes to duration, intensity, or blur size in any game immediately apply to all tracked games.
  - Automatic migration preserves existing customized game overrides seamlessly.
- **Add New Application Profile Drawer Dropdown Sizing**:
  - Doubled closed control height of "Animation Style" and "Notification Priority" dropdowns from 56px to 112px for enhanced click targets and readability.
  - Preserved vertical text and chevron centering across standard and high-DPI displays.

## [2.1] - 2026-10-14

### Added
- **German Localization & 5-Language Key Parity**:
  - Added native German (`de-DE`) localization alongside English (`en-US`), Spanish (`es-ES`), French (`fr-FR`), and Turkish (`tr-TR`).
  - Added national flags and native language labels in the sidebar language selection menu.
  - Reached 100% key parity across all 250+ UI string resources in all five languages.
- **Per-Game Glow Duration, Intensity, and Blur Size Overrides**:
  - Added executable-level configuration drawer allowing users to customize duration (500â€“15000 ms), intensity (10â€“100%), and blur size (5â€“100 px) per tracked game.
  - Unset properties cleanly inherit global settings and game reduction multipliers.
  - Safe range clamping and path normalization (`NormalizeGameIdentifier`) across case variations.
- **Tracked Games List & Grid Views**:
  - Segmented view switcher supporting both compact List and visual Grid layouts for tracked game cards.
  - Persistent `GamingViewMode` preference saved to application settings.
- **Non-Blocking Hero UI Animated Toast Notifications**:
  - Thread-safe `ToastNotificationService` displaying modern animated toast cards (Info, Success, Warning, Error) in the bottom-right corner.
  - 1.5-second debouncing window preventing notification flooding from rapid duplicate events.
  - Exception sanitization ensuring sensitive filesystem paths are never leaked to user-facing toasts while preserving full diagnostic data in logs.

### Changed
- **New Application Profile Modal Sizing**:
  - Doubled vertical height of Animation Style and Notification Priority ComboBoxes (56px) for comfortable interaction and clean typography.
- **Sidebar & Accessibility Motion Synchronization**:
  - Perfectly centered icons in collapsed navigation sidebar with tooltips.
  - Synchronized `MotionPolicy` across all controls; enabling Reduce Motion or Reduce Animations instantly eliminates scaling, slider animations, and transition delays.

## [2.0] - 2026-10-07

### Added
- **Multi-Language Localization Foundation**:
  - Core `LocalizationService` supporting dynamic runtime switching between English, Spanish, French, and Turkish without application restart.
  - Interactive sidebar language selector with immediate UI re-rendering.
- **Gaming Animation Testing & Simulation**:
  - Added live game animation test preview button in Gaming view.
  - Simulated active game mode triggers for testing overlay response.
- **Localized System Tray & Notifications**:
  - Localized system tray context menu items and status tooltips.

## [1.6] - 2026-09-27

### Added
- **True Circular Shockwave Ripple**:
  - Anchored Ripple animation to exact screen center `(ActualWidth / 2, ActualHeight / 2)`.
  - Geometric true circular shockwave with `BrushMappingMode.Absolute` (`RadiusX == RadiusY`), preventing elliptical distortion on 16:9, 21:9 ultrawide, and custom aspect ratios.
  - Annular hollow shockwave expanding cleanly beyond screen corners (`maxRadius = diagonal * 1.10`) with zero clipping.
  - Full Reduce Motion accessibility compliance.
- **Unified RGB Spectrum Architecture**:
  - Built `GlowSpectrumBrushFactory` providing screen-space absolute coordinate mapping for RGB across all four edges, core border, and ambient spill.
  - Eliminated the right-edge color jump/seam bug in Pulse, Sweep, Ambient, and Comet engines.
  - Synchronized rainbow stops and uniform bloom directional masks.
- **Applications Grid View & Modern Cards**:
  - Hero UI-inspired segmented view switcher `[List] [Grid]` in Tracked Applications header.
  - Modern responsive Grid Cards with profile color badge, category, active status toggle, and action buttons.
  - AppSettings persistence for selected `ApplicationsViewMode`.
- **Automatic Updates via GitHub Releases**:
  - Added non-blocking `UpdateService` checking latest releases via GitHub API.
  - SHA256 integrity verification against `SHA256.txt`.
  - Downgrade protection and offline fail-safe behavior.
  - Settings UI card with update toggle, last-check timestamp, and manual check button.
- **Hero UI Design Language Enhancements**:
  - Modernized ToolTips, Close Buttons, and Segmented controls following 21st.dev/Hero UI guidelines with native WPF styles and dynamic theme tokens.

### Changed
- **Color Theme System Refinement**:
  - Removed legacy Amethyst palette.
  - Migrated "Nubank" royal purple palette to become the user-facing "Amethyst" theme.
  - Backward compatibility migration converting legacy "Nubank" and "Amethyst" configs seamlessly.
  - Canonical chromatic ordering based on HSL color proximity (Standard, Zen, Amber, Mocha, Burgundy, Sakura, Bubblegum, Amethyst, Violet, Indigo, Sapphire, Nature).

## [1.5] - 2026-09-27

### Added
- **AI Desktop Applications Integration**:
  - Expanded ready application profiles with built-in configurations for Claude, ChatGPT, Microsoft Copilot, and Google Gemini.
  - Native Windows identity resolver integration mapping official AUMIDs, MSIX package identities, and process identifiers without fragile title substrings.
  - Added application `Category` classification ("AI Assistants", "Messaging", "Gaming", "Media").
  - RGB spectrum visualization for color badges in application profile cards.

### Fixed
- **Button Click / Press Animation Target Isolation**:
  - Confined press/click animations strictly to genuine clickable `Button` targets.
  - Eliminated unwanted scaling and click feedback on parent containers, cards, grids, stack panels, and sidebar navigation blocks (`NavigationViewItem`).
- **RGB Spectrum Full Glow Rendering**:
  - Fixed issue where only a thin outer border showed RGB while the glow area fell back to static red.
  - Applied the continuous animated RGB spectrum brush across all glow bloom layers (top, bottom, left, right edge blooms, ambient spill, and inner border).
- **Ripple Radial Shockwave Animation**:
  - Re-architected Ripple animation into an expanding annular shockwave expanding from screen center to the edges.
  - Dynamic aspect-ratio compensation ensuring perfectly circular waves across ultrawide, square, and vertical monitors without clipping or edge distortions.
- **Enhanced Comet Animation**:
  - Boosted Comet visibility with a brilliant nucleus head, glowing bloom layer, and rich trailing tail.
  - Full RGB spectrum and theme color compatibility with smooth perimeter motion.
- **Enhanced Sweep Beam Animation**:
  - Replaced thin 1px stripe with a wide, luminous light beam featuring feathered glow transitions (dark â†’ soft glow â†’ vibrant core â†’ bright sweep peak â†’ dark) and ambient bloom.
- **Collapsed Sidebar Icon Centering**:
  - Resolved sidebar icon misalignment when collapsed; icons now align perfectly along horizontal and vertical centers in compact mode.

## [1.4] - 2026-09-26

### Added
- **13 Curated Color Themes & Light/Dark Variants**:
  - Standard, Zen, Indigo, Sapphire, Burgundy, Nature, Amethyst, Mocha, Sakura, Amber, Nubank, Violet, and Bubblegum.
  - Independent Theme and Mode (System / Light / Dark) architecture with automatic Windows theme synchronization.
- **Spectrum RGB Glow Mode**:
  - Rainbow spectrum neon border glow supporting continuous color cycling and static reduced-motion presentation.
  - Full compatibility across Pulse, Ambient, Sweep, Comet, and Ripple styles.
- **Modernized Visual Design System**:
  - Origin UI inspired solid-thumb sliders with crisp active/inactive track definition.
  - Refined floating dropdown / ComboBox controls with fluid popups.
  - Modernized sidebar with active item indicators, subtle hover states, and smooth transitions.
  - Non-blocking skeleton shimmer loading for deferred tabs.
- **Comprehensive Reduce Motion Policy**:
  - Global animation suppression turning off all non-essential UI transitions, hover states, ripples, and shimmers.

### Fixed
- **Corner Ripple Artifacts**:
  - Eliminated corner clipping and boundary clipping on rounded screen edges.
- **Comet & Sweep Edge Lines**:
  - Removed artificial solid edge stripes along non-active borders during dynamic sweep and comet animations.

## [1.3] - 2026-09-20

### Added
- **Performance & Lazy Loading**:
  - View caching optimizations and memory footprint reduction.

## [1.2] - 2026-09-08

### Added
- **UI/UX Polish**:
  - Settings dashboard layout refinements and single-file publish tuning.

## [1.1] - 2026-09-05

### Added
- **Self-Contained Windows Distribution**:
  - Fully self-contained .NET 9 single-file packaging (`NotiGlow.exe`, ~187 MB) embedding the complete runtime and managed assemblies.
  - Native DirectX and WPF rendering libraries (`wpfgfx_cor3.dll`, `D3DCompiler_47_cor3.dll` etc.) bundled alongside the executable to prevent startup extraction lag and `%TEMP%` file locks.
  - Target Windows 10/11 x64 systems run immediately without needing .NET Desktop Runtime, SDKs, or developer tools.
- **Windows Installer (`NotiGlow-Setup-x64.exe`)**:
  - Modern Inno Setup 6 dual-mode installer supporting both standard user (`PrivilegesRequired=lowest`) and administrative installations.
  - Start Menu program group integration and optional Desktop shortcut.
  - Clean uninstaller (`unins000.exe`) with full Windows Settings / Control Panel uninstallation support.
  - Application settings isolated in `%APPDATA%\NotiGlow\settings.json` to prevent Program Files write-permission issues.
- **Portable ZIP Package (`NotiGlow_1.1_win-x64.zip`)**:
  - Clean zero-install standalone archive containing only essential end-user runtime files.
- **CI/CD Release Automation Hardening**:
  - Updated GitHub Actions workflow for automated self-contained building, Inno Setup compilation, and SHA-256 generation.

## [1.0] - 2026-09-05

### Added
- **Ambient Screen-Edge Glow Engine**:
  - Continuous 4-edge screen lighting with corner gradient blending.
  - 5 distinct animation styles: `Pulse`, `Sweep`, `Ambient`, `Comet`, and `Ripple`.
  - Configurable edge thickness, blur radius, glow duration, peak opacity, and custom hex/RGB colors.
  - Transparent, click-through, non-activating Win32 topmost overlay (`WS_EX_TRANSPARENT`, `WS_EX_LAYERED`, `WS_EX_NOACTIVATE`).
- **Windows Notification Integration**:
  - Real-time toast event detection using native Windows Runtime `UserNotificationListener` APIs.
  - In-memory SHA-256 sliding-window (2.5 seconds) deduplication to prevent repetitive triggers.
  - Granular notification priority filtering.
- **Per-Application Profiles**:
  - Custom color, animation motion, duration, and intensity matching per application process/AppId.
  - One-click profile duplication and editing in the settings dashboard.
  - Clean default fallback configuration when no custom profile matches.
- **Display & Hardware Protections**:
  - Multi-monitor support with targeted rendering modes (Active Monitor, Primary Display, All Displays).
  - Per-Monitor V2 DPI awareness supporting high-DPI and ultrawide resolutions.
  - OLED-friendly display mode with peak luminance dampening and true black preservation.
  - Foreground game detection with automatic distraction reduction (dimming glow intensity up to 60%).
- **Fluent Desktop Experience**:
  - Modern Windows 11 Fluent UI dashboard powered by WPF-UI 4.3.0 with Dark and Light mode support.
  - System tray icon with quick actions (dashboard toggle, monitoring pause/resume, exit).
  - Single-instance enforcement via Win32 named mutex (`NotiGlow_SingleInstance_Mutex`).
  - Zero idle CPU/GPU consumption when overlay windows are hidden.
  - JSON settings export, import, and factory reset capabilities.
- **Packaging & CI**:
  - Portable x64 distribution package (`NotiGlow_1.0_win-x64.zip`).
  - Inno Setup installer script (`NotiGlow-Setup.iss`).
  - GitHub Actions CI pipeline for Windows x64 .NET 9 build and unit test verification.

[2.1]: https://github.com/owergungor/NotiGlow/releases/tag/v2.1
[2.0]: https://github.com/owergungor/NotiGlow/releases/tag/v2.0
[1.6]: https://github.com/owergungor/NotiGlow/releases/tag/v1.6
[1.5]: https://github.com/owergungor/NotiGlow/releases/tag/v1.5
[1.4]: https://github.com/owergungor/NotiGlow/releases/tag/v1.4
[1.3]: https://github.com/owergungor/NotiGlow/releases/tag/v1.3
[1.2]: https://github.com/owergungor/NotiGlow/releases/tag/v1.2
[1.1]: https://github.com/owergungor/NotiGlow/releases/tag/v1.1
[1.0]: https://github.com/owergungor/NotiGlow/releases/tag/v1.0
