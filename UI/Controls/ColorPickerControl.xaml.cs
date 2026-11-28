using System;
using System.Collections.Generic;
using Windows.ApplicationModel.DataTransfer;
using Windows.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using NotiGlow.Core.Helpers;
using NotiGlow.Services;

namespace NotiGlow.UI.Controls
{
    public sealed partial class ColorPickerControl : UserControl
    {
        public sealed record ColorPresetItem(string Hex, string Name);

        public static readonly DependencyProperty SelectedColorHexProperty =
            DependencyProperty.Register(
                nameof(SelectedColorHex),
                typeof(string),
                typeof(ColorPickerControl),
                new PropertyMetadata("#5865F2", OnSelectedColorHexChanged));

        public string SelectedColorHex
        {
            get => (string)GetValue(SelectedColorHexProperty);
            set => SetValue(SelectedColorHexProperty, value);
        }

        public event EventHandler<string>? ColorChanged;

        public static readonly IReadOnlyList<ColorPresetItem> PresetDefinitions = new List<ColorPresetItem>
        {
            new("#DC2626", "Red"),
            new("#FF5226", "Orange-Red"),
            new("#F98404", "Orange"),
            new("#F5B700", "Amber"),
            new("#FDE047", "Yellow"),
            new("#84CC16", "Yellow-Green"),
            new("#16A34A", "Green"),
            new("#06B6D4", "Turquoise"),
            new("#2563EB", "Blue"),
            new("#4F46E5", "Indigo"),
            new("#9333EA", "Purple"),
            new("#D946EF", "Fuchsia"),
            new("#EC4899", "Pink"),
            new("#FFFFFF", "White")
        };

        private sealed class SwatchTileRefs
        {
            public Button Button { get; init; } = null!;
            public FontIcon CheckIcon { get; init; } = null!;
            public string Hex { get; init; } = string.Empty;
        }

        private readonly Dictionary<string, SwatchTileRefs> _tileRefs = new(StringComparer.OrdinalIgnoreCase);
        private bool _isUpdating = false;

        public ColorPickerControl()
        {
            this.InitializeComponent();
            PresetPalette.ItemsSource = PresetDefinitions;
            Loaded += (s, e) =>
            {
                ThemeService.ThemeChanged += OnThemeChanged;
                UpdateVisuals(SelectedColorHex);
            };
            Unloaded += (s, e) =>
            {
                ThemeService.ThemeChanged -= OnThemeChanged;
            };
        }

        private void OnThemeChanged(object? sender, EventArgs e)
        {
            DispatcherQueue?.TryEnqueue(() => UpdateSelectionVisuals(SelectedColorHex));
        }

        private void PresetPalette_ElementPrepared(ItemsRepeater sender, ItemsRepeaterElementPreparedEventArgs args)
        {
            if (args.Index < 0 || args.Index >= PresetDefinitions.Count) return;
            var preset = PresetDefinitions[args.Index];

            if (args.Element is Border wrapper)
            {
                if (wrapper.Child is Button existingBtn &&
                    existingBtn.Tag is SwatchTileRefs existingRefs &&
                    string.Equals(existingRefs.Hex, preset.Hex, StringComparison.OrdinalIgnoreCase))
                {
                    ApplySwatchSelectionStyle(existingRefs, IsPresetSelected(SelectedColorHex, preset.Hex));
                    return;
                }

                wrapper.Child = BuildSwatchTile(preset);
            }
        }

        private Button BuildSwatchTile(ColorPresetItem preset)
        {
            Color color = ColorHelper.ParseColor(preset.Hex);

            var checkIcon = new FontIcon
            {
                Glyph = "\uE73E",
                FontSize = 14,
                Foreground = new SolidColorBrush(GetContrastingCheckColor(color)),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Visibility = Visibility.Collapsed
            };

            var swatchSurface = new Border
            {
                CornerRadius = new CornerRadius(8),
                Background = new SolidColorBrush(color),
                BorderBrush = new SolidColorBrush(Color.FromArgb(64, 136, 136, 136)),
                BorderThickness = new Thickness(1),
                Child = checkIcon
            };

            var btn = new Button
            {
                Style = (Style)Resources["PresetSwatchButtonStyle"],
                Content = swatchSurface
            };
            AutomationProperties.SetName(btn, preset.Name);

            var refs = new SwatchTileRefs
            {
                Button = btn,
                CheckIcon = checkIcon,
                Hex = preset.Hex
            };
            btn.Tag = refs;
            btn.Click += (s, e) => SelectedColorHex = preset.Hex;

            _tileRefs[preset.Hex] = refs;
            ApplySwatchSelectionStyle(refs, IsPresetSelected(SelectedColorHex, preset.Hex));
            return btn;
        }

        public static Color GetContrastingCheckColor(Color swatchColor)
        {
            double luminance = (0.299 * swatchColor.R + 0.587 * swatchColor.G + 0.114 * swatchColor.B) / 255.0;
            return luminance > 0.65
                ? Color.FromArgb(255, 20, 20, 20)
                : Color.FromArgb(255, 255, 255, 255);
        }

        private static bool IsPresetSelected(string? selectedHex, string presetHex)
        {
            if (string.IsNullOrWhiteSpace(selectedHex) || ColorHelper.IsRgbSpectrum(selectedHex))
            {
                return false;
            }
            return string.Equals(selectedHex.Trim(), presetHex, StringComparison.OrdinalIgnoreCase);
        }

        private static void OnSelectedColorHexChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ColorPickerControl control && e.NewValue is string newHex)
            {
                control.UpdateVisuals(newHex);
                control.ColorChanged?.Invoke(control, newHex);
            }
        }

        private void UpdateVisuals(string hex)
        {
            if (_isUpdating) return;
            _isUpdating = true;
            try
            {
                bool isRgb = ColorHelper.IsRgbSpectrum(hex);

                if (!isRgb)
                {
                    Color color = ColorHelper.ParseColor(hex);
                    ColorPreviewBrush.Color = color;
                    HexInput.Text = hex;
                    NativeColorPicker.Color = color;
                }
                else
                {
                    HexInput.Text = "RGB";
                }

                UpdateSelectionVisuals(hex);
            }
            finally
            {
                _isUpdating = false;
            }
        }

        private void UpdateSelectionVisuals(string hex)
        {
            bool isRgb = ColorHelper.IsRgbSpectrum(hex);
            IconRgbCheck.Visibility = isRgb ? Visibility.Visible : Visibility.Collapsed;
            ApplyHeaderButtonState(BtnRgbOption, isRgb);

            bool matchesAnyPreset = false;
            foreach (var refs in _tileRefs.Values)
            {
                bool isSelected = IsPresetSelected(hex, refs.Hex);
                if (isSelected) matchesAnyPreset = true;
                ApplySwatchSelectionStyle(refs, isSelected);
            }

            bool isCustomActive = !isRgb && !matchesAnyPreset;
            ApplyHeaderButtonState(BtnToggleCustom, isCustomActive || PnlCustomHex.Visibility == Visibility.Visible);
        }

        private static void ApplySwatchSelectionStyle(SwatchTileRefs refs, bool isSelected)
        {
            refs.CheckIcon.Visibility = isSelected ? Visibility.Visible : Visibility.Collapsed;

            var res = Application.Current?.Resources;
            if (isSelected && res != null && res.TryGetValue("AccentColor", out var accentObj) && accentObj is Brush accentBrush)
            {
                refs.Button.BorderBrush = accentBrush;
            }
            else
            {
                refs.Button.BorderBrush = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));
            }
        }

        private static void ApplyHeaderButtonState(Button button, bool isSelected)
        {
            var res = Application.Current?.Resources;
            if (res == null) return;

            if (isSelected)
            {
                if (res.TryGetValue("AccentColor", out var accentObj) && accentObj is Brush accentBrush)
                    button.BorderBrush = accentBrush;
                if (res.TryGetValue("NavActiveBackground", out var activeBgObj) && activeBgObj is Brush activeBg)
                    button.Background = activeBg;
                button.BorderThickness = new Thickness(1.5);
            }
            else
            {
                if (res.TryGetValue("BorderColor", out var borderObj) && borderObj is Brush borderBrush)
                    button.BorderBrush = borderBrush;
                if (res.TryGetValue("ControlBackground", out var ctrlBgObj) && ctrlBgObj is Brush ctrlBg)
                    button.Background = ctrlBg;
                button.BorderThickness = new Thickness(1);
            }
        }

        private void BtnRgbOption_Click(object sender, RoutedEventArgs e)
        {
            SelectedColorHex = "RGB";
        }

        private void BtnToggleCustom_Click(object sender, RoutedEventArgs e)
        {
            bool willShow = PnlCustomHex.Visibility != Visibility.Visible;
            PnlCustomHex.Visibility = willShow ? Visibility.Visible : Visibility.Collapsed;
            IconCustomChevron.Glyph = willShow ? "\uE70E" : "\uE70D";
            UpdateSelectionVisuals(SelectedColorHex);
        }

        private void NativeColorPicker_ColorChanged(ColorPicker sender, ColorChangedEventArgs args)
        {
            if (_isUpdating) return;
            SelectedColorHex = ColorHelper.ToCanonicalHex(args.NewColor);
        }

        private void HexInput_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_isUpdating) return;
            string text = HexInput.Text.Trim();
            if (ColorHelper.IsRgbSpectrum(text))
            {
                SelectedColorHex = "RGB";
            }
            else if (ColorHelper.TryParseHex(text, out _))
            {
                SelectedColorHex = text.StartsWith("#") ? text : "#" + text;
            }
        }

        private void BtnCopyHex_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var package = new DataPackage();
                package.SetText(SelectedColorHex);
                Clipboard.SetContent(package);
            }
            catch { }
        }

        public static double HueFromPosition(double x, double width) =>
            width <= 0 ? 0 : Math.Clamp(x / width, 0, 1) * 360;

        public static (double Saturation, double Value) SatValFromPosition(Windows.Foundation.Point pos, double width, double height) =>
            (width <= 0 ? 0 : Math.Clamp(pos.X / width, 0, 1),
             height <= 0 ? 0 : 1.0 - Math.Clamp(pos.Y / height, 0, 1));
    }
}
