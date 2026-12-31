using System;
using System.Collections.Generic;
using Avalonia.Media;
using SteelsFab.Appearance;

namespace SteelsFab.CadCam
{
    /// <summary>Display colors for interactive canvases, independent of document and export settings.</summary>
    public static partial class CanvasTheme
    {
        private static readonly Color LegacyBackground = Color.FromRgb(239, 239, 239);
        private static readonly ThemeColors Light = new(false);
        private static readonly ThemeColors Dark = new(true);
        private static readonly Color LightBackground = FromRgb(Light.Canvas);
        private static readonly Color DarkBackground = FromRgb(Dark.Canvas);
        [ThreadStatic]
        private static Dictionary<(Color Ink, Color Background), Color>? inkCache;

        /// <summary>The canvas background to show for the configured color.</summary>
        public static Color Background(Color configured, bool dark)
        {
            return configured == LegacyBackground ? (dark ? DarkBackground : LightBackground) : configured;
        }

        /// <summary>The sheet fill that suits a canvas background.</summary>
        public static Color Sheet(Color background)
        {
            return background == DarkBackground ? FromRgb(Dark.Sheet)
            : background == LightBackground ? FromRgb(Light.Sheet) : background;
        }

        internal static Color Grid(Color background)
        {
            if (background == DarkBackground)
            {
                return FromRgb(Dark.Grid);
            }

            if (background == LightBackground)
            {
                return FromRgb(Light.Grid);
            }

            byte neutral = Contrast(Colors.White, background) > Contrast(Colors.Black, background)
                ? byte.MaxValue : byte.MinValue;
            return Mix(background, neutral, 38);
        }

        /// <summary>The grid lines on round values, stronger than the ones between them.</summary>
        internal static Color WideGrid(Color background)
        {
            Color grid = Grid(background);
            byte neutral = Contrast(Colors.White, background) > Contrast(Colors.Black, background)
                ? byte.MaxValue : byte.MinValue;
            return Mix(grid, neutral, 34);
        }

        private static Color FromRgb(uint value)
        {
            return Color.FromRgb((byte)(value >> 16), (byte)(value >> 8), (byte)value);
        }

        /// <summary>A line color that stays readable on the background.</summary>
        public static Color Ink(Color configured, Color background)
        {
            Dictionary<(Color Ink, Color Background), Color> cache = inkCache ??= [];
            if (!cache.TryGetValue((configured, background), out Color adjusted))
            {
                adjusted = ImproveContrast(configured, background);
                if (cache.Count >= 512)
                {
                    cache.Clear();
                }
                cache.Add((configured, background), adjusted);
            }
            return adjusted;
        }

        private static Color ImproveContrast(Color configured, Color background)
        {
            const double minimumContrast = 4.5;
            if (configured.A == 0 || Contrast(configured, background) >= minimumContrast)
            {
                return configured;
            }

            // Shift the color toward the better contrasting neutral while retaining its hue and alpha.
            byte neutral = Contrast(Colors.White, background) > Contrast(Colors.Black, background)
                ? byte.MaxValue : byte.MinValue;
            if (configured.R == configured.G && configured.G == configured.B)
            {
                byte comfortableInk = neutral == byte.MaxValue ? (byte)224 : (byte)29;
                Color outline = Color.FromArgb(configured.A, comfortableInk, comfortableInk, comfortableInk);
                if (Contrast(outline, background) >= minimumContrast)
                {
                    return outline;
                }
            }
            int low = 0;
            int high = 256;
            while (high - low > 1)
            {
                int amount = (high + low) / 2;
                Color adjusted = Mix(configured, neutral, amount);
                if (Contrast(adjusted, background) >= minimumContrast)
                {
                    high = amount;
                }
                else
                {
                    low = amount;
                }
            }
            return Mix(configured, neutral, high);
        }

        /// <summary>The contrast ratio between two colors.</summary>
        public static double Contrast(Color first, Color second)
        {
            double a = Luminance(first);
            double b = Luminance(second);
            return (Math.Max(a, b) + 0.05) / (Math.Min(a, b) + 0.05);
        }

        private static Color Mix(Color color, byte neutral, int amount)
        {
            byte Channel(byte value)
            {
                return (byte)(((value * (256 - amount)) + (neutral * amount)) / 256);
            }

            return Color.FromArgb(color.A, Channel(color.R), Channel(color.G), Channel(color.B));
        }

        private static double Luminance(Color color)
        {
            static double Linear(byte channel)
            {
                double value = channel / 255d;
                return value <= 0.04045 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4);
            }
            return (0.2126 * Linear(color.R)) + (0.7152 * Linear(color.G)) + (0.0722 * Linear(color.B));
        }
    }
}
