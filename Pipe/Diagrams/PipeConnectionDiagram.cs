using System;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Styling;
using Vector = Avalonia.Vector;

namespace SteelsCAM.Pipe
{
    public sealed class PipeConnectionDiagram : Canvas, IDisposable
    {
        private const int DiagramWidth = 380;
        private const int DiagramHeight = 250;
        private const int RasterScale = 2;
        private PipeConnection.Template template;
        private PipePreviewPart[] model;
        private (Vector3 Right, Vector3 Up, Vector3 Eye) camera;
        private Matrix4x4 projection;
        private readonly Image illustration = new()
        {
            Width = DiagramWidth,
            Height = DiagramHeight,
            Stretch = Stretch.Fill,
            IsHitTestVisible = false
        };
        private WriteableBitmap? artwork;

        public PipeConnectionDiagram()
        {
            Width = DiagramWidth;
            Height = DiagramHeight;
            Loaded += (_, _) => DrawArtwork();
            ActualThemeVariantChanged += (_, _) => DrawArtwork();
        }

        public string Connection
        {
            get => template.ToString();
            set
            {
                template = Enum.Parse<PipeConnection.Template>(value);
                model = PipeConnection.BuildDiagramModel(template);
                bool radial = template == PipeConnection.Template.Radial;
                bool secondary = PipeConnection.HasSecondary(template);
                double elevation = template switch
                {
                    PipeConnection.Template.Radial => 4,
                    PipeConnection.Template.Plane or PipeConnection.Template.Expert => -15,
                    PipeConnection.Template.Axial => throw new NotImplementedException(),
                    _ => 6
                };
                camera = PipeCatalogArt.Camera(elevation, radial ? 0 : 10);
                projection = PipeCatalogArt.FitProjection(model, camera, DiagramWidth, DiagramHeight,
                    panY: radial ? 0 : -14, horizontalMargin: secondary ? 76 : 60, verticalMargin: radial ? 42 : 70);
                AddAnnotations(PipeConnection.DefaultDimensions(template), radial, secondary);
                DrawArtwork();
            }
        }

        private void DrawArtwork()
        {
            if (!IsLoaded || model is null)
            {
                return;
            }

            ClearArtwork();
            PixelSize size = new(DiagramWidth * RasterScale, DiagramHeight * RasterScale);
            PipeCatalogArt.Raster raster = new(size.Width, size.Height);
            bool dark = ActualThemeVariant == ThemeVariant.Dark;
            int[] pixels = PipeCatalogArt.Draw(raster, model, dark, camera,
                projection: projection * Matrix4x4.CreateScale(RasterScale));
            artwork = new WriteableBitmap(size, new Vector(96, 96), PixelFormat.Bgra8888, AlphaFormat.Premul);
            using (ILockedFramebuffer buffer = artwork.Lock())
            {
                for (int y = 0; y < size.Height; y++)
                {
                    Marshal.Copy(pixels, y * size.Width, buffer.Address + (y * buffer.RowBytes), size.Width);
                }
            }
            illustration.Source = artwork;
        }

        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnDetachedFromVisualTree(e);
            ClearArtwork();
        }

        private void ClearArtwork()
        {
            illustration.Source = null;
            artwork?.Dispose();
            artwork = null;
        }

        private void AddAnnotations(int[] dimensions, bool radial, bool secondary)
        {
            Children.Clear();
            Children.Add(illustration);
            float radius = dimensions[1] * .5f;
            Point origin = Screen(Vector3.Zero);
            Point mainStart = Screen(new Vector3(-dimensions[5], 0, 0));
            Point mainEnd = Screen(new Vector3(dimensions[3] - dimensions[5], 0, 0));
            float secondaryEndX = template == PipeConnection.Template.Plane
                ? dimensions[16] * .5f : dimensions[16] - dimensions[5];
            Point secondaryEnd = Screen(new Vector3(secondaryEndX, dimensions[22], 0));

            if (radial)
            {
                AddStroke("centerline", origin, Screen(Vector3.UnitX * (radius + 84)));
            }
            else
            {
                AddStroke("centerline", mainStart, mainEnd);
                Dimension(mainStart, origin, new Vector(0, 38), "K1");
                Dimension(mainStart, mainEnd, new Vector(0, 60), "L");
            }
            if (secondary)
            {
                Point basePoint = Screen(new Vector3(secondaryEndX, 0, 0));
                Dimension(basePoint, secondaryEnd, new Vector(22, 0), "K2");
                Label("B", secondaryEnd + new Vector(10, -19), "part-label");
            }

            for (int branch = 0; branch < 3; branch++)
            {
                double angle = dimensions[7 + (branch * 5)];
                int length = dimensions[8 + (branch * 5)];
                Vector3 axis = PipeTemplateModel.Direction(angle);
                Point end = Screen(axis * length);
                Vector outward = ((Vector)(end - origin)).Normalize();
                Point mark = end + (outward * 16);
                if (secondary)
                {
                    PipePreviewPart pipe = model.Single(part => part.SelectionKey == branch + 1);
                    Vector3[] rim = pipe.RimLoops(includeInnerRims: false).Last();
                    Vector3 join = rim.Aggregate(Vector3.Zero, (sum, point) => sum + point) / rim.Length;
                    mark = Screen(join * .66f) + new Vector(branch == 2 ? -19 : 19, 5);
                }
                Label($"B{branch + 1}", mark, "part-label");
                if (!secondary)
                {
                    AddStroke("centerline", origin, end);
                    Angle(angle, radius + 16 + (26 * branch), $"W{branch + 1}");
                }
            }
            Label("A", radial ? origin + new Vector(0, 17) : mainStart + new Vector(24, 0), "part-label");
        }

        private Point Screen(Vector3 world)
        {
            Vector3 point = Vector3.Transform(world, projection);
            return new Point(point.X, point.Y);
        }

        private void Dimension(Point a, Point b, Vector offset, string label)
        {
            Point start = a + offset;
            Point end = b + offset;
            Vector extension = offset.Normalize() * 4;
            AddStroke("guide", a, start + extension);
            AddStroke("guide", b, end + extension);
            AddStroke("dimension", start, end);
            Arrow(start, end);
            Arrow(end, start);
            Label(label, start + ((end - start) * .5), "dimension-label");
        }

        private void Angle(double angle, float radius, string label)
        {
            const int steps = 32;
            Point[] points = new Point[steps + 1];
            for (int step = 0; step <= steps; step++)
            {
                points[step] = Screen(PipeTemplateModel.Direction(angle * step / steps) * radius);
            }

            AddPath("dimension", points);
            Arrow(points[0], points[1]);
            Arrow(points[^1], points[^2]);
            Point mid = points[steps / 2];
            Label(label, mid + (((Vector)(mid - Screen(Vector3.Zero))).Normalize() * 8), "dimension-label");
        }

        private void Arrow(Point tip, Point from)
        {
            Vector axis = ((Vector)(tip - from)).Normalize();
            Vector cross = new Vector(-axis.Y, axis.X) * 2.5;
            Point root = tip - (axis * 6);
            AddPath("arrow", [tip, root + cross, root - cross], closed: true);
        }

        private void AddStroke(string style, Point start, Point end)
        {
            AddPath(style, [start, end]);
        }

        private void AddPath(string style, Point[] points, bool closed = false)
        {
            StreamGeometry geometry = new();
            using (StreamGeometryContext outline = geometry.Open())
            {
                outline.BeginFigure(points[0], closed);
                for (int index = 1; index < points.Length; index++)
                {
                    outline.LineTo(points[index]);
                }

                outline.EndFigure(closed);
            }
            Children.Add(new Path { Classes = { style }, Data = geometry });
        }

        private void Label(string text, Point point, string style)
        {
            Border label = new() { Classes = { style }, Width = 25, Height = 20, Child = new TextBlock { Text = text } };
            SetLeft(label, Math.Clamp(point.X - (label.Width / 2), 0, DiagramWidth - label.Width));
            SetTop(label, Math.Clamp(point.Y - (label.Height / 2), 0, DiagramHeight - label.Height));
            Children.Add(label);
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}
