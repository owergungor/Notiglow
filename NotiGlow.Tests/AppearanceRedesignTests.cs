using System;
using System.IO;
using System.Linq;
using Windows.UI;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NotiGlow.Core.Helpers;
using NotiGlow.Services;
using NotiGlow.UI.Controls;

namespace NotiGlow.Tests
{
    [TestClass]
    public class AppearanceRedesignTests
    {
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
        public void AppearanceView_RemovesLivePreview_AndUsesAccentColorTitleAtTop()
        {
            string xaml = File.ReadAllText(Path.Combine(GetRepoRoot(), "UI", "Views", "AppearanceView.xaml"));
            string codeBehind = File.ReadAllText(Path.Combine(GetRepoRoot(), "UI", "Views", "AppearanceView.xaml.cs"));

            Assert.IsFalse(xaml.Contains("AppearancePreview", StringComparison.Ordinal), "Live Preview control must be removed from AppearanceView.xaml.");
            Assert.IsFalse(xaml.Contains("EdgePreviewControl", StringComparison.Ordinal), "EdgePreviewControl must be removed from AppearanceView.xaml.");
            Assert.IsFalse(xaml.Contains("Live Preview", StringComparison.OrdinalIgnoreCase), "AppearanceView.xaml must not contain Live Preview text.");
            Assert.IsFalse(codeBehind.Contains("AppearancePreview", StringComparison.Ordinal), "AppearancePreview references must be removed from AppearanceView.xaml.cs.");
            Assert.IsFalse(codeBehind.Contains("UpdatePreview(", StringComparison.Ordinal), "Unused UpdatePreview method must be removed from AppearanceView.xaml.cs.");

            int colorSectionIdx = xaml.IndexOf("x:Name=\"TxtSectionColorPreview\"", StringComparison.Ordinal);
            int colorPickerIdx = xaml.IndexOf("x:Name=\"DefaultColorPicker\"", StringComparison.Ordinal);
            int animSectionIdx = xaml.IndexOf("x:Name=\"TxtSectionAnimation\"", StringComparison.Ordinal);
            int geomSectionIdx = xaml.IndexOf("x:Name=\"TxtSectionGeometry\"", StringComparison.Ordinal);

            Assert.IsTrue(colorSectionIdx > 0, "Accent Color section header must exist.");
            Assert.IsTrue(colorPickerIdx > colorSectionIdx, "ColorPickerControl must be inside the top Accent Color block.");
            Assert.IsTrue(colorPickerIdx < animSectionIdx, "Accent Color block must appear above Animation Style & Timing.");
            Assert.IsTrue(animSectionIdx < geomSectionIdx, "Animation Style & Timing must appear above Geometry & Border.");

            // Verify localized Appearance.ColorSection no longer mentions Live Preview
            var loc = LocalizationService.Instance;
            string prevLang = loc.CurrentLanguage;
            try
            {
                loc.SetLanguage("en-US", persist: false);
                Assert.AreEqual("Accent Color", loc.GetString("Appearance.ColorSection"));
                loc.SetLanguage("tr-TR", persist: false);
                Assert.AreEqual("Vurgu Rengi", loc.GetString("Appearance.ColorSection"));
            }
            finally
            {
                loc.SetLanguage(prevLang, persist: false);
            }
        }

        [TestMethod]
        public void ColorPickerControl_UsesStrictSingleRowSwatchOnlyLayout_WithHorizontalScroll()
        {
            string xaml = File.ReadAllText(Path.Combine(GetRepoRoot(), "UI", "Controls", "ColorPickerControl.xaml"));
            string codeBehind = File.ReadAllText(Path.Combine(GetRepoRoot(), "UI", "Controls", "ColorPickerControl.xaml.cs"));

            Assert.IsFalse(xaml.Contains("<GridView", StringComparison.Ordinal), "Old GridView should not be used.");
            Assert.IsFalse(xaml.Contains("MaximumRowsOrColumns=\"2\"", StringComparison.Ordinal), "Preset Colors must be strictly single-row, never 2 rows.");
            Assert.IsFalse(xaml.Contains("TxtActiveColorSummary", StringComparison.Ordinal), "Preset Colors must not display color name or HEX summary text.");
            Assert.IsTrue(xaml.Contains("<StackLayout Orientation=\"Horizontal\"", StringComparison.Ordinal), "Preset Colors must use horizontal StackLayout for guaranteed single-row layout.");
            Assert.IsTrue(xaml.Contains("HorizontalScrollBarVisibility=\"Auto\"", StringComparison.Ordinal), "Narrow windows must allow horizontal scrolling to preserve single-row layout.");
            Assert.IsTrue(xaml.Contains("PresetSwatchButtonStyle", StringComparison.Ordinal), "Swatches must use dedicated equal-size Fluent button style.");
            Assert.IsTrue(xaml.Contains("IconPresetColorsTitle", StringComparison.Ordinal), "Preset Colors header must include Paintbrush icon.");
            Assert.IsTrue(xaml.Contains("Glyph=\"&#xE771;\"", StringComparison.Ordinal), "Preset Colors header icon must use Fluent Personalize/Paintbrush glyph (E771).");
            Assert.IsTrue(xaml.Contains("BtnRgbOption", StringComparison.Ordinal), "RGB button must be preserved.");
            Assert.IsTrue(xaml.Contains("BtnToggleCustom", StringComparison.Ordinal), "Custom button must be preserved.");
            Assert.IsFalse(codeBehind.Contains("new TextBlock", StringComparison.Ordinal), "Preset swatches must be visual-only with no color name or HEX TextBlock.");
        }

        [TestMethod]
        public void ColorPickerControl_PresetDefinitions_Follow14ColorChromaticSpectrum_WithDistinctAdjacentSwatches()
        {
            var presets = ColorPickerControl.PresetDefinitions;
            Assert.AreEqual(14, presets.Count, "Expected 14 curated spectrum preset colors.");
            Assert.AreEqual("#FFFFFF", presets[presets.Count - 1].Hex, "White (#FFFFFF) must be the last preset color.");

            var uniqueHexes = presets.Select(p => p.Hex.ToUpperInvariant()).Distinct().Count();
            Assert.AreEqual(presets.Count, uniqueHexes, "All preset hex values must be unique.");

            for (int i = 0; i < presets.Count; i++)
            {
                Assert.IsTrue(ColorHelper.TryParseHex(presets[i].Hex, out _), $"Invalid preset hex: {presets[i].Hex}");
                if (i > 0)
                {
                    Color prev = ColorHelper.ParseColor(presets[i - 1].Hex);
                    Color curr = ColorHelper.ParseColor(presets[i].Hex);
                    double dist = Math.Sqrt(
                        Math.Pow(curr.R - prev.R, 2) +
                        Math.Pow(curr.G - prev.G, 2) +
                        Math.Pow(curr.B - prev.B, 2));
                    Assert.IsTrue(dist >= 40.0,
                        $"Adjacent presets '{presets[i - 1].Name}' ({presets[i - 1].Hex}) and '{presets[i].Name}' ({presets[i].Hex}) are too similar (RGB distance={dist:0.0}).");
                }
            }
        }

        [TestMethod]
        public void ColorPickerControl_ContrastingCheckColor_AdaptsToLightAndDarkSwatches()
        {
            var onWhite = ColorPickerControl.GetContrastingCheckColor(Color.FromArgb(255, 255, 255, 255));
            var onYellow = ColorPickerControl.GetContrastingCheckColor(Color.FromArgb(255, 253, 224, 71));
            var onBlue = ColorPickerControl.GetContrastingCheckColor(Color.FromArgb(255, 37, 99, 235));

            Assert.IsTrue(onWhite.R < 50 && onWhite.G < 50 && onWhite.B < 50, "White swatch must use dark checkmark.");
            Assert.IsTrue(onYellow.R < 50 && onYellow.G < 50 && onYellow.B < 50, "Bright yellow swatch must use dark checkmark.");
            Assert.AreEqual(255, onBlue.R);
            Assert.AreEqual(255, onBlue.G);
            Assert.AreEqual(255, onBlue.B);
        }
    }
}
