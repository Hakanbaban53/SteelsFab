using System;
using System.Collections.Generic;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using RgbColor = System.Drawing.Color;

namespace SteelsCAM.CadCam.Rendering
{
    public class DisplayColors
    {
        internal static readonly Color DefaultShadowShapeColor = Colors.DarkOliveGreen;
        internal static readonly Color DefaultCommonCutColor = Colors.OrangeRed;
        internal static readonly Color DefaultNodePointBorderColor = Colors.Blue;

        internal const float ErrorOpacity = 0.5f;
        internal static IBrush ErrorBrush { get; } = new ImmutableSolidColorBrush(Colors.Red, ErrorOpacity);

        private readonly Dictionary<Color, IBrush> brushes = [];
        internal Dictionary<string, IBrush> PartFillBrushes { get; } = [];

        internal bool UsesScreenColors { get; private set; }
        internal Color SheetColor { get; private set; }
        internal Color GridColor { get; private set; }
        internal IBrush SelectedPartFill { get; private set; }

        public Color BackgroundColor { get; private set; }
        public Color DrawingColor { get; private set; }
        public Color SelectedObjectColor { get; private set; }
        public Color MarkingColor { get; private set; }
        public Color OpenShapeColor { get; private set; }
        public Color ToolPathColor { get; private set; }
        public Color RemnantColor { get; private set; }
        public Color InvalidRemnantColor { get; private set; }
        public Color DimensionColor { get; private set; }
        public Color GuideLineColor { get; private set; }
        public Color PiercingHoleColor { get; private set; }
        public Color BevelPiercingHoleColor { get; private set; }
        public Color ZeroPiercingHoleColor { get; private set; }
        public Color CrossHairLinesColor { get; private set; }
        public Color TopBevelColor { get; private set; }
        public Color BottomBevelColor { get; private set; }
        public Color CutEdgeColor { get; private set; }
        public Color NotCutEdgeColor { get; private set; }
        public Color SnapPointColor { get; private set; }
        public Color AcquiredSnapPointColor { get; private set; }
        public Color TrackLineColor { get; private set; }
        public Color LeadInColor { get; private set; }
        public Color LeadOutColor { get; private set; }
        public Color ShadowShapeColor { get; private set; }
        public Color CommonCutColor { get; private set; }
        public Color NodePointBorderColor { get; private set; }
        public Color OriginPointColor { get; private set; }

        public DisplayColors(Configuration configuration_0, bool screen = false)
        {
            SetColor(configuration_0, screen);
        }

        public void SetColor(Configuration configuration_0, bool screen = false)
        {
            brushes.Clear();
            UsesScreenColors = screen;
            Color configuredBackground = configuration_0.BackgroundColor;
            BackgroundColor = screen ? CanvasTheme.Background(configuredBackground, AppTheme.IsDark) : configuredBackground;
            SheetColor = screen ? CanvasTheme.Sheet(BackgroundColor) : BackgroundColor;
            GridColor = screen ? CanvasTheme.Grid(BackgroundColor) : Colors.Transparent;
            DrawingColor = ResolveInk(configuration_0.DrawingColor);
            SelectedObjectColor = ResolveInk(configuration_0.SelectedObjectColor);
            SelectedPartFill = new ImmutableSolidColorBrush(SelectedObjectColor, 0.28);
            MarkingColor = ResolveInk(configuration_0.MarkingColor);
            OpenShapeColor = ResolveInk(configuration_0.OpenShapeColor);
            ToolPathColor = ResolveInk(configuration_0.ToolPathColor);
            RemnantColor = ResolveInk(configuration_0.RemnantColor);
            InvalidRemnantColor = ResolveInk(configuration_0.InvalidRemnantColor);
            DimensionColor = ResolveInk(configuration_0.DimensionColor);
            GuideLineColor = ResolveInk(configuration_0.GuideLineColor);
            PiercingHoleColor = ResolveInk(configuration_0.PiercingHoleColor);
            BevelPiercingHoleColor = ResolveInk(configuration_0.BevelPiercingHoleColor);
            ZeroPiercingHoleColor = ResolveInk(configuration_0.ZeroPiercingHoleColor);
            CrossHairLinesColor = ResolveInk(configuration_0.CrossHairLinesColor);
            TopBevelColor = ResolveInk(configuration_0.TopBevelColor);
            BottomBevelColor = ResolveInk(configuration_0.BottomBevelColor);
            CutEdgeColor = ResolveInk(configuration_0.CutEdgeColor);
            NotCutEdgeColor = ResolveInk(configuration_0.NotCutEdgeColor);
            SnapPointColor = ResolveInk(configuration_0.SnapPointColor);
            AcquiredSnapPointColor = ResolveInk(configuration_0.AcquiredSnapPointColor);
            TrackLineColor = ResolveInk(configuration_0.TrackLineColor);
            LeadInColor = ResolveInk(configuration_0.LeadInColor);
            LeadOutColor = ResolveInk(configuration_0.LeadOutColor);
            ShadowShapeColor = ResolveInk(DefaultShadowShapeColor);
            CommonCutColor = ResolveInk(DefaultCommonCutColor);
            NodePointBorderColor = ResolveInk(DefaultNodePointBorderColor);
            OriginPointColor = ResolveInk(Colors.Red);
        }

        internal Color ColorFromEnum(CommonEnums.eDrawingColorType type)
        {
            return type switch
            {
                CommonEnums.eDrawingColorType.BackgroundColor => BackgroundColor,
                CommonEnums.eDrawingColorType.DrawingColor => DrawingColor,
                CommonEnums.eDrawingColorType.SelectedObjectColor => SelectedObjectColor,
                CommonEnums.eDrawingColorType.MarkingColor => MarkingColor,
                CommonEnums.eDrawingColorType.OpenShapeColor => OpenShapeColor,
                CommonEnums.eDrawingColorType.ToolPathColor => ToolPathColor,
                CommonEnums.eDrawingColorType.RemnantColor => RemnantColor,
                CommonEnums.eDrawingColorType.LeadInColor => LeadInColor,
                CommonEnums.eDrawingColorType.LeadOutColor => LeadOutColor,
                CommonEnums.eDrawingColorType.ShadowShape => ShadowShapeColor,
                CommonEnums.eDrawingColorType.CommonCutColor => CommonCutColor,
                CommonEnums.eDrawingColorType.OverlappingColor => Colors.Orange,
                CommonEnums.eDrawingColorType.ErrorColor => Colors.Red,
                CommonEnums.eDrawingColorType.PiercingHoleColor => PiercingHoleColor,
                CommonEnums.eDrawingColorType.TopBevelColor => TopBevelColor,
                CommonEnums.eDrawingColorType.BottomBevelColor => BottomBevelColor,
                CommonEnums.eDrawingColorType.BevelPiercingHoleColor => BevelPiercingHoleColor,
                CommonEnums.eDrawingColorType.InvalidRemnantColor => InvalidRemnantColor,
                CommonEnums.eDrawingColorType.SnapPointColor => SnapPointColor,
                CommonEnums.eDrawingColorType.TrackLineColor => TrackLineColor,
                CommonEnums.eDrawingColorType.AcquiredSnapPointColor => AcquiredSnapPointColor,
                CommonEnums.eDrawingColorType.GuideLineColor => GuideLineColor,
                CommonEnums.eDrawingColorType.ZeroPiercingHoleColor => ZeroPiercingHoleColor,
                CommonEnums.eDrawingColorType.CrossHairLinesColor => CrossHairLinesColor,
                CommonEnums.eDrawingColorType.CutEdgeColor => CutEdgeColor,
                CommonEnums.eDrawingColorType.NotCutEdgeColor => NotCutEdgeColor,
                CommonEnums.eDrawingColorType.OriginPointColor => OriginPointColor,
                CommonEnums.eDrawingColorType.DimensionColor => throw new NotImplementedException(),
                CommonEnums.eDrawingColorType.UsedSheetPortion => throw new NotImplementedException(),
                CommonEnums.eDrawingColorType.MicroJointShape => throw new NotImplementedException(),
                CommonEnums.eDrawingColorType.LastCutEdge => throw new NotImplementedException(),
                CommonEnums.eDrawingColorType.BevelSelectedObjectColor => throw new NotImplementedException(),
                _ => DrawingColor,
            };
        }

        private Color ResolveInk(Color configured)
        {
            return UsesScreenColors ? CanvasTheme.Ink(configured, BackgroundColor) : configured;
        }

        internal IBrush GetStrokeCasing(Color stroke)
        {
            return !UsesScreenColors || stroke.A < byte.MaxValue
                ? null
                : (IBrush)(CanvasTheme.Ink(Colors.Black, stroke) == Colors.Black ? Brushes.Black : Brushes.White);
        }

        internal IBrush GetBrush(Color color)
        {
            if (!brushes.TryGetValue(color, out IBrush brush))
            {
                brushes.Add(color, brush = new ImmutableSolidColorBrush(color));
            }

            return brush;
        }

        // Keeps the integer HSL rounding of the legacy part-fill palette.
        internal static RgbColor LightenPartFill(RgbColor color)
        {
            const int range = 240;
            const int rgbMax = 255;
            const int sixth = range / 6;
            int max = Math.Max(color.R, Math.Max(color.G, color.B));
            int min = Math.Min(color.R, Math.Min(color.G, color.B));
            int sum = max + min;
            int spread = max - min;
            int lightness = (sum * range + rgbMax) / (2 * rgbMax);
            int lighter = lightness + ((lightness + range + 1) / 2 - lightness) / 2;
            if (spread == 0)
            {
                int gray = lighter * rgbMax / range;
                return RgbColor.FromArgb(gray, gray, gray);
            }

            int saturationBase = lightness <= range / 2 ? sum : 2 * rgbMax - sum;
            int saturation = (spread * range + saturationBase / 2) / saturationBase;
            int redOffset = HueOffset(color.R);
            int greenOffset = HueOffset(color.G);
            int blueOffset = HueOffset(color.B);
            int hue = max == color.R ? blueOffset - greenOffset
                : max == color.G ? 2 * sixth + redOffset - blueOffset
                : 4 * sixth + greenOffset - redOffset;
            int high = lighter <= range / 2
                ? (lighter * (range + saturation) + range / 2) / range
                : lighter + saturation - (lighter * saturation + range / 2) / range;
            int low = 2 * lighter - high;
            return RgbColor.FromArgb(Channel(hue + 2 * sixth), Channel(hue), Channel(hue - 2 * sixth));

            int HueOffset(int channel)
            {
                return ((max - channel) * sixth + spread / 2) / spread;
            }

            int Channel(int angle)
            {
                angle = (angle + range) % range;
                int value = angle switch
                {
                    < sixth => low + ((high - low) * angle + sixth / 2) / sixth,
                    < 3 * sixth => high,
                    < 4 * sixth => low + ((high - low) * (4 * sixth - angle) + sixth / 2) / sixth,
                    _ => low
                };
                return (value * rgbMax + range / 2) / range;
            }
        }
    }
}
