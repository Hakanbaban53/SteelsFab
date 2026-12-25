using SteelsFab.Pipe.Geometry;
using System;
using Avalonia;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using Avalonia.Styling;

namespace SteelsFab.Pipe.Diagrams
{
    internal sealed class PipeDiagramTube : Path
    {
        public static readonly StyledProperty<Point> ShadingStartProperty =
            AvaloniaProperty.Register<PipeDiagramTube, Point>(nameof(ShadingStart));
        public static readonly StyledProperty<Point> ShadingEndProperty =
            AvaloniaProperty.Register<PipeDiagramTube, Point>(nameof(ShadingEnd));
        public static readonly StyledProperty<int> MaterialIndexProperty =
            AvaloniaProperty.Register<PipeDiagramTube, int>(nameof(MaterialIndex));

        public PipeDiagramTube()
        {
            ActualThemeVariantChanged += (_, _) => UpdateShading();
        }

        public Point ShadingStart
        {
            get => GetValue(ShadingStartProperty);
            set => SetValue(ShadingStartProperty, value);
        }

        public Point ShadingEnd
        {
            get => GetValue(ShadingEndProperty);
            set => SetValue(ShadingEndProperty, value);
        }

        public int MaterialIndex
        {
            get => GetValue(MaterialIndexProperty);
            set => SetValue(MaterialIndexProperty, value);
        }

        protected override Type StyleKeyOverride => typeof(Path);

        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);
            if (change.Property == ShadingStartProperty || change.Property == ShadingEndProperty ||
                change.Property == MaterialIndexProperty)
            {
                UpdateShading();
            }
        }

        private void UpdateShading()
        {
            if (ShadingStart == ShadingEnd)
            {
                return;
            }

            System.Drawing.Color metal = PipeCatalogArt.Metal(MaterialIndex, ActualThemeVariant == ThemeVariant.Dark);
            Fill = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(ShadingStart, RelativeUnit.Absolute),
                EndPoint = new RelativePoint(ShadingEnd, RelativeUnit.Absolute),
                GradientStops =
                {
                    new GradientStop(Tone(.55), 0),
                    new GradientStop(Tone(.84), .17),
                    new GradientStop(Tone(1, .42), .36),
                    new GradientStop(Tone(1, .65), .46),
                    new GradientStop(Tone(1, .24), .57),
                    new GradientStop(Tone(.80), .77),
                    new GradientStop(Tone(.47), 1)
                }
            };

            Color Tone(double exposure, double highlight = 0)
            {
                return Color.FromRgb(
                Channel(metal.R, exposure, highlight), Channel(metal.G, exposure, highlight), Channel(metal.B, exposure, highlight));
            }

            static byte Channel(byte value, double exposure, double highlight)
            {
                return (byte)Math.Round((value * exposure * (1 - highlight)) + (byte.MaxValue * highlight));
            }
        }
    }
}
