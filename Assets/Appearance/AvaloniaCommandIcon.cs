using System;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Platform;

namespace SteelsFab.Appearance
{
    /// <summary>Draws the icon of a command by its name.</summary>
    public sealed class AvaloniaCommandIcon : Control
    {
        /// <summary>Defines the <see cref="IconName"/> property.</summary>
        public static readonly StyledProperty<string?> IconNameProperty =
            AvaloniaProperty.Register<AvaloniaCommandIcon, string?>(nameof(IconName));
        /// <summary>Defines the <see cref="Foreground"/> property.</summary>
        public static readonly StyledProperty<IBrush> ForegroundProperty =
            AvaloniaProperty.Register<AvaloniaCommandIcon, IBrush>(nameof(Foreground), Brushes.Black);

        private string? loadedName;
        private CommandIconSvg? design;
        private Geometry[] outlines = [];

        static AvaloniaCommandIcon()
        {
            AffectsRender<AvaloniaCommandIcon>(IconNameProperty, ForegroundProperty);
        }

        /// <summary>The name of the icon to draw.</summary>
        public string? IconName
        {
            get => GetValue(IconNameProperty);
            set => SetValue(IconNameProperty, value);
        }

        /// <summary>The brush the icon is drawn with.</summary>
        public IBrush Foreground
        {
            get => GetValue(ForegroundProperty);
            set => SetValue(ForegroundProperty, value);
        }

        /// <inheritdoc/>
        public override void Render(DrawingContext context)
        {
            string? name = IconName;
            if (string.IsNullOrEmpty(name) || Bounds.Width <= 0 || Bounds.Height <= 0)
            {
                return;
            }

            if (design == null || loadedName != name)
            {
                using Stream stream = AssetLoader.Open(new Uri($"avares://SteelsFab.CadCam/CommandIcons/{name}.svg"));
                design = CommandIconSvg.Read(stream);
                outlines = [.. design.Layers.Select(layer => StreamGeometry.Parse(layer.Path))];
                loadedName = name;
            }

            double[] box = design.ViewBox;
            double scale = Math.Min(Bounds.Width / box[2], Bounds.Height / box[3]);
            Matrix transform = new(scale, 0, 0, scale,
                ((Bounds.Width - (box[2] * scale)) / 2) - (box[0] * scale),
                ((Bounds.Height - (box[3] * scale)) / 2) - (box[1] * scale));
            ArgumentNullException.ThrowIfNull(context);
            using DrawingContext.PushedState viewport = context.PushTransform(transform);
            using DrawingContext.PushedState clip = context.PushClip(new Rect(box[0], box[1], box[2], box[3]));
            for (int i = 0; i < outlines.Length; i++)
            {
                CommandIconSvg.Layer layer = design.Layers[i];
                Pen? pen = layer.Width <= 0 ? null : new Pen(Paint(layer.StrokeColor), layer.Width,
                    layer.Dashes.Length == 0 ? null : new DashStyle(layer.Dashes, layer.DashOffset),
                    layer.LineCap == "round" ? PenLineCap.Round : layer.LineCap == "square" ? PenLineCap.Square : PenLineCap.Flat,
                    layer.LineJoin == "round" ? PenLineJoin.Round : layer.LineJoin == "bevel" ? PenLineJoin.Bevel : PenLineJoin.Miter);
                double[]? matrix = layer.Transform;
                using DrawingContext.PushedState layerTransform = context.PushTransform(matrix == null ? Matrix.Identity
                    : new Matrix(matrix[0], matrix[1], matrix[2], matrix[3], matrix[4], matrix[5]));
                using DrawingContext.PushedState opacity = context.PushOpacity(layer.Opacity);
                context.DrawGeometry(layer.Fill ? Paint(layer.FillColor) : null, pen, outlines[i]);
            }
        }

        private IBrush Paint(string? color)
        {
            return color == null ? Foreground : new SolidColorBrush(Color.Parse(color));
        }
    }
}
