using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NotiGlow.Core.Helpers;
using NotiGlow.Models;
using NotiGlow.Services;

namespace NotiGlow.Tests
{
    [TestClass]
    public class ApplicationsEditAndStyleDistributionTests
    {
        private string _tempDir = string.Empty;

        [TestInitialize]
        public void Setup()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), $"NotiGlow_AppEditDist_{Guid.NewGuid():N}");
            Directory.CreateDirectory(_tempDir);
        }

        [TestCleanup]
        public void Cleanup()
        {
            try
            {
                if (Directory.Exists(_tempDir))
                {
                    Directory.Delete(_tempDir, true);
                }
            }
            catch { }
        }

        private string GetRepoRoot()
        {
            string dir = AppDomain.CurrentDomain.BaseDirectory;
            for (int i = 0; i < 8; i++)
            {
                if (File.Exists(Path.Combine(dir, "NotiGlow.csproj")))
                {
                    return dir;
                }
                dir = Directory.GetParent(dir)?.FullName ?? dir;
            }
            throw new DirectoryNotFoundException("Could not locate NotiGlow repository root.");
        }

        [TestMethod]
        public void ApplicationsView_And_GamingView_UseGeneratedUnloadObject_NotDirectXamlMarkupHelper()
        {
            string root = GetRepoRoot();
            string appsCode = File.ReadAllText(Path.Combine(root, "UI", "Views", "ApplicationsView.xaml.cs"));
            string gamingCode = File.ReadAllText(Path.Combine(root, "UI", "Views", "GamingView.xaml.cs"));

            Assert.IsFalse(appsCode.Contains("XamlMarkupHelper.UnloadObject(", StringComparison.Ordinal),
                "ApplicationsView must call generated UnloadObject(editor) so DisconnectUnloadedObject clears PnlEditProfile.");
            Assert.IsTrue(appsCode.Contains("UnloadObject(editor);", StringComparison.Ordinal),
                "ApplicationsView must unload PnlEditProfile via generated UnloadObject(editor).");
            Assert.IsTrue(appsCode.Contains("editor.ResetState();", StringComparison.Ordinal),
                "ApplicationsView must reset editor state on unload.");
            Assert.IsTrue(appsCode.Contains("PnlEditProfile == null || PnlEditProfile.Parent == null", StringComparison.Ordinal),
                "ApplicationsView.EnsureEditorLoaded must verify both null field and visual tree attachment.");

            Assert.IsFalse(gamingCode.Contains("XamlMarkupHelper.UnloadObject(", StringComparison.Ordinal),
                "GamingView must call generated UnloadObject(editor) so DisconnectUnloadedObject clears PnlEditGameOverride.");
            Assert.IsTrue(gamingCode.Contains("UnloadObject(editor);", StringComparison.Ordinal),
                "GamingView must unload PnlEditGameOverride via generated UnloadObject(editor).");
        }

        [TestMethod]
        public void ApplicationsEditFlow_SaveMultipleAppsAndCancel_Repeated12Times_PreservesEachAppIndependently()
        {
            string profilesPath = Path.Combine(_tempDir, "profiles.json");
            string settingsPath = Path.Combine(_tempDir, "settings.json");

            var settingsService = new SettingsService(settingsPath);
            var profileService = new ProfileService(profilesPath);

            var appA = new AppProfile
            {
                AppId = "AppA.exe",
                Name = "Alpha App",
                ExecutablePath = Path.Combine(_tempDir, "AppA.exe"),
                Category = AppCategoryHelper.CategoryGeneral,
                ColorHex = "#112233",
                Style = GlowStyle.Pulse,
                DurationMs = 3000,
                Intensity = 0.70,
                GlowSize = 24,
                CornerRadius = 4,
                IsCustom = true
            };
            var appB = new AppProfile
            {
                AppId = "AppB.exe",
                Name = "Beta App",
                ExecutablePath = Path.Combine(_tempDir, "AppB.exe"),
                Category = AppCategoryHelper.CategoryGeneral,
                ColorHex = "#445566",
                Style = GlowStyle.Sweep,
                DurationMs = 4000,
                Intensity = 0.80,
                GlowSize = 32,
                CornerRadius = 8,
                IsCustom = true
            };
            var appC = new AppProfile
            {
                AppId = "AppC.exe",
                Name = "Gamma App",
                ExecutablePath = Path.Combine(_tempDir, "AppC.exe"),
                Category = AppCategoryHelper.CategoryGeneral,
                ColorHex = "#778899",
                Style = GlowStyle.Ambient,
                DurationMs = 5000,
                Intensity = 0.90,
                GlowSize = 40,
                CornerRadius = 12,
                IsCustom = true
            };

            profileService.AddOrUpdateProfile(appA);
            profileService.AddOrUpdateProfile(appB);
            profileService.AddOrUpdateProfile(appC);

            var styles = GlowStyleDistributor.SupportedStyles;

            for (int round = 0; round < 12; round++)
            {
                // 1. Open App A, edit and Save
                var currentA = profileService.GetProfile("AppA.exe")!;
                var editedA = new AppProfile
                {
                    AppId = currentA.AppId,
                    Name = currentA.Name,
                    ExecutablePath = currentA.ExecutablePath,
                    Category = currentA.Category,
                    Enabled = currentA.Enabled,
                    ColorHex = $"#AA{round:X2}11",
                    Style = styles[round % styles.Count],
                    DurationMs = 2000 + (round * 250),
                    Intensity = 0.50 + (round * 0.03),
                    GlowSize = 20 + round,
                    CornerRadius = round,
                    Priority = NotificationPriority.High,
                    IsCustom = true
                };
                AppCategoryHelper.ApplyCategorySync(
                    editedA,
                    profileService,
                    settingsService,
                    customGlowEnabled: true,
                    originalIdentifier: AppCategoryHelper.GetPrimaryIdentifier(currentA));

                // 2. Open App B, edit and Save
                var currentB = profileService.GetProfile("AppB.exe")!;
                var editedB = new AppProfile
                {
                    AppId = currentB.AppId,
                    Name = currentB.Name,
                    ExecutablePath = currentB.ExecutablePath,
                    Category = currentB.Category,
                    Enabled = currentB.Enabled,
                    ColorHex = $"#BB{round:X2}22",
                    Style = styles[(round + 2) % styles.Count],
                    DurationMs = 3500 + (round * 200),
                    Intensity = 0.45 + (round * 0.04),
                    GlowSize = 40 + round,
                    CornerRadius = 16 - (round % 8),
                    Priority = NotificationPriority.Low,
                    IsCustom = true
                };
                AppCategoryHelper.ApplyCategorySync(
                    editedB,
                    profileService,
                    settingsService,
                    customGlowEnabled: true,
                    originalIdentifier: AppCategoryHelper.GetPrimaryIdentifier(currentB));

                // 3. Open App C, mutate local draft and Cancel (do not apply)
                var currentC = profileService.GetProfile("AppC.exe")!;
                var cancelledDraftC = new AppProfile
                {
                    AppId = currentC.AppId,
                    Name = "Should Not Be Saved",
                    ColorHex = "#FF0000",
                    Style = GlowStyle.Ripple,
                    DurationMs = 9999
                };
                Assert.AreNotEqual(currentC.Name, cancelledDraftC.Name);

                // Verify App A, B saved cleanly and App C was never altered
                var afterA = profileService.GetProfile("AppA.exe")!;
                var afterB = profileService.GetProfile("AppB.exe")!;
                var afterC = profileService.GetProfile("AppC.exe")!;

                Assert.AreEqual($"#AA{round:X2}11", afterA.ColorHex);
                Assert.AreEqual(styles[round % styles.Count], afterA.Style);
                Assert.AreEqual(2000 + (round * 250), afterA.DurationMs);

                Assert.AreEqual($"#BB{round:X2}22", afterB.ColorHex);
                Assert.AreEqual(styles[(round + 2) % styles.Count], afterB.Style);
                Assert.AreEqual(3500 + (round * 200), afterB.DurationMs);

                Assert.AreEqual("Gamma App", afterC.Name);
                Assert.AreEqual("#778899", afterC.ColorHex);
                Assert.AreEqual(GlowStyle.Ambient, afterC.Style);
                Assert.AreEqual(5000, afterC.DurationMs);
            }

            // Reload from disk to verify persistence
            var reloaded = new ProfileService(profilesPath);
            Assert.AreEqual("#AA0B11", reloaded.GetProfile("AppA.exe")!.ColorHex);
            Assert.AreEqual("#BB0B22", reloaded.GetProfile("AppB.exe")!.ColorHex);
            Assert.AreEqual("#778899", reloaded.GetProfile("AppC.exe")!.ColorHex);
        }

        [TestMethod]
        public void GlowStyleDistributor_DistributesAllSupportedStylesEvenlyAndRandomly()
        {
            var newApps = Enumerable.Range(1, 25).Select(i => new AppProfile
            {
                AppId = $"DetectedApp{i}.exe",
                Name = $"Detected App {i}",
                Style = GlowStyle.Pulse
            }).ToList();

            GlowStyleDistributor.AssignBalancedStyles(Array.Empty<AppProfile>(), newApps, new Random(42));

            var counts = newApps.GroupBy(p => p.Style).ToDictionary(g => g.Key, g => g.Count());
            Assert.AreEqual(GlowStyleDistributor.SupportedStyles.Count, counts.Count,
                "All 5 supported styles (including Ripple) must be represented across 25 detected apps.");
            foreach (var style in GlowStyleDistributor.SupportedStyles)
            {
                Assert.AreEqual(5, counts[style], $"Expected balanced count of 5 for {style}, got {counts[style]}.");
            }

            // Verify another seed yields a different assignment order (not a fixed round-robin sequence)
            var secondBatch = Enumerable.Range(1, 25).Select(i => new AppProfile
            {
                AppId = $"DetectedApp{i}.exe",
                Name = $"Detected App {i}",
                Style = GlowStyle.Pulse
            }).ToList();
            GlowStyleDistributor.AssignBalancedStyles(Array.Empty<AppProfile>(), secondBatch, new Random(999));

            bool anyDifference = false;
            for (int i = 0; i < 25; i++)
            {
                if (newApps[i].Style != secondBatch[i].Style)
                {
                    anyDifference = true;
                    break;
                }
            }
            Assert.IsTrue(anyDifference, "Different random seeds should produce randomized assignment orders.");
        }

        [TestMethod]
        public void ProfileService_SyncInstalledProfiles_PersistsAcrossRescanAndRestart_AndProtectsManualProfiles()
        {
            string profilesPath = Path.Combine(_tempDir, "profiles_dist.json");
            File.WriteAllText(profilesPath, "[]");

            // Create existing manual profile before scan
            var manualProfile = new AppProfile
            {
                AppId = "CustomEditor.exe",
                Name = "Custom Editor",
                ExecutablePath = Path.Combine(_tempDir, "CustomEditor.exe"),
                ColorHex = "#FF00AA",
                Style = GlowStyle.Ripple,
                IsCustom = true
            };
            File.WriteAllText(profilesPath, System.Text.Json.JsonSerializer.Serialize(new[] { manualProfile }));
            var service = new ProfileService(profilesPath);

            // First detection batch: 15 newly detected apps + the already-existing CustomEditor
            List<AppProfile> BuildDetectedBatch(int count)
            {
                var list = new List<AppProfile>
                {
                    new AppProfile
                    {
                        AppId = "CustomEditor.exe",
                        Name = "Custom Editor",
                        ExecutablePath = Path.Combine(_tempDir, "CustomEditor.exe"),
                        Style = GlowStyle.Pulse,
                        IsCustom = false
                    }
                };
                for (int i = 1; i <= count; i++)
                {
                    list.Add(new AppProfile
                    {
                        AppId = $"App{i:D2}.exe",
                        Name = $"App {i:D2}",
                        ExecutablePath = Path.Combine(_tempDir, $"App{i:D2}.exe"),
                        Style = GlowStyle.Pulse,
                        IsCustom = false
                    });
                }
                return list;
            }

            int added1 = service.SyncInstalledProfiles(BuildDetectedBatch(15), new Random(12345), pruneMissingFiles: false);
            Assert.AreEqual(15, added1);

            // Manual profile must remain untouched
            Assert.AreEqual(GlowStyle.Ripple, service.GetProfile("CustomEditor.exe")!.Style);
            Assert.AreEqual("#FF00AA", service.GetProfile("CustomEditor.exe")!.ColorHex);

            // Snapshot assigned styles for all 15 detected apps
            var firstSnapshot = service.Profiles.ToDictionary(p => p.AppId, p => p.Style, StringComparer.OrdinalIgnoreCase);

            // Verify all 5 styles are represented and balanced (max - min <= 1)
            var styleCounts = service.Profiles.GroupBy(p => p.Style).Select(g => g.Count()).ToList();
            Assert.AreEqual(5, styleCounts.Count);
            Assert.IsTrue(styleCounts.Max() - styleCounts.Min() <= 1, "Assigned styles must remain balanced.");

            // User manually edits App03 to GlowStyle.Comet
            var app03 = service.GetProfile("App03.exe")!;
            app03.Style = GlowStyle.Comet;
            app03.ColorHex = "#00FFCC";
            service.AddOrUpdateProfile(app03);

            // Re-scan with the same 15 apps + 5 brand new apps (App16..App20)
            int added2 = service.SyncInstalledProfiles(BuildDetectedBatch(20), new Random(67890), pruneMissingFiles: false);
            Assert.AreEqual(5, added2);

            // Verify existing detected apps kept their exact original styles and user's manual edit on App03 was preserved
            foreach (var kv in firstSnapshot)
            {
                if (kv.Key.Equals("App03.exe", StringComparison.OrdinalIgnoreCase))
                {
                    Assert.AreEqual(GlowStyle.Comet, service.GetProfile("App03.exe")!.Style);
                    Assert.AreEqual("#00FFCC", service.GetProfile("App03.exe")!.ColorHex);
                }
                else
                {
                    Assert.AreEqual(kv.Value, service.GetProfile(kv.Key)!.Style,
                        $"Style for existing app '{kv.Key}' must not change on rescan.");
                }
            }

            // Simulate app restart by loading a fresh ProfileService from disk
            var restarted = new ProfileService(profilesPath);
            Assert.AreEqual(21, restarted.Profiles.Count);
            Assert.AreEqual(GlowStyle.Ripple, restarted.GetProfile("CustomEditor.exe")!.Style);
            Assert.AreEqual(GlowStyle.Comet, restarted.GetProfile("App03.exe")!.Style);
            foreach (var p in service.Profiles)
            {
                Assert.AreEqual(p.Style, restarted.GetProfile(p.AppId)!.Style,
                    $"Style for '{p.AppId}' must persist across restart.");
            }
        }

        [TestMethod]
        public void ReduceMotion_SafelyDowngradesAssignedDynamicStyles_WithoutMutatingSavedProfile()
        {
            string profilesPath = Path.Combine(_tempDir, "profiles_rm.json");
            string settingsPath = Path.Combine(_tempDir, "settings_rm.json");
            var settingsService = new SettingsService(settingsPath);
            settingsService.Current.ReduceMotion = true;
            var profileService = new ProfileService(profilesPath);
            var glowManager = new GlowManager(settingsService, profileService);

            foreach (var dynamicStyle in new[] { GlowStyle.Sweep, GlowStyle.Comet, GlowStyle.Ripple })
            {
                var profile = new AppProfile
                {
                    AppId = $"Dyn_{dynamicStyle}.exe",
                    Name = $"Dyn {dynamicStyle}",
                    Style = dynamicStyle,
                    DurationMs = 5000,
                    Intensity = 0.85
                };

                var adjusted = glowManager.AdjustProfileParameters(profile, settingsService.Current);
                Assert.AreEqual(GlowStyle.Ambient, adjusted.Style,
                    $"ReduceMotion must downgrade {dynamicStyle} to Ambient at render time.");
                Assert.IsTrue(adjusted.DurationMs <= 2500, "ReduceMotion must cap duration to <= 2500ms.");
                Assert.AreEqual(dynamicStyle, profile.Style,
                    "ReduceMotion must not overwrite the user's saved profile style.");
            }
        }
    }
}
