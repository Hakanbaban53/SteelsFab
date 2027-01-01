using System;
using System.Globalization;
using Vector3 = System.Numerics.Vector3;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace SteelsFab.CadCam.Shared.Graphics.Scene3D
{
    internal static class ViewportGizmos
    {
        internal const int AxesSize = 80;
        internal const int CubeSize = 100;
        private const float HalfFace = 0.575f;

        internal readonly record struct Face(string Label, Vector3 Normal, Vector3 Up, Color Color);

        internal static readonly Face Front = new("F", Vector3.UnitX, Vector3.UnitZ, Color.FromRgb(206, 57, 55));
        internal static readonly Face Back = new("B", -Vector3.UnitX, Vector3.UnitZ, Color.FromRgb(206, 57, 55));
        internal static readonly Face Left = new("L", Vector3.UnitY, Vector3.UnitZ, Color.FromRgb(52, 149, 55));
        internal static readonly Face Right = new("R", -Vector3.UnitY, Vector3.UnitZ, Color.FromRgb(52, 149, 55));
        internal static readonly Face Top = new("U", Vector3.UnitZ, Vector3.UnitY, Color.FromRgb(107, 106, 255));
        internal static readonly Face Bottom = new("D", -Vector3.UnitZ, -Vector3.UnitY, Color.FromRgb(107, 106, 255));

        private static readonly Face[] Faces = [Front, Back, Left, Right, Top, Bottom];
        private static readonly ImmutablePen Ring = new(new ImmutableSolidColorBrush(Color.FromUInt32(0xff929292)), 6);

        internal static void DrawAxes(DrawingContext context, ViewportCamera camera, Color labels)
        {
            ViewportProjection projection = GizmoProjection(camera, AxesSize);
            _ = projection.TryProject(Vector3.Zero, out Point origin);
            Axis(Vector3.UnitX, "X", Color.FromRgb(215, 62, 60));
            Axis(Vector3.UnitY, "Y", Color.FromRgb(73, 165, 70));
            Axis(Vector3.UnitZ, "Z", Color.FromRgb(91, 115, 224));

            void Axis(Vector3 direction, string text, Color color)
            {
                _ = projection.TryProject(direction * 0.91f, out Point end);
                Vector delta = end - origin;
                if (delta.SquaredLength < 5)
                {
                    return;
                }

                Vector unit = delta / delta.Length;
                Vector normal = new(-unit.Y, unit.X);
                ImmutableSolidColorBrush brush = new(color);
                context.DrawLine(new Pen(brush, 2), origin, end);
                Point tail = end - (unit * 6);
                Span<Point> tip = [end, tail + (normal * 2.7), tail - (normal * 2.7)];
                context.DrawGeometry(brush, null, Polygon(tip, true));
                Text(context, text, end + (unit * 6), 12, labels);
            }
        }

        internal static void DrawCube(DrawingContext context, ViewportCamera camera)
        {
            ViewportProjection projection = GizmoProjection(camera, CubeSize);
            Span<Point> ring = stackalloc Point[36];
            for (int i = 0; i < ring.Length; i++)
            {
                double angle = Math.Tau * i / ring.Length;
                _ = projection.TryProject(new Vector3((float)Math.Cos(angle), (float)Math.Sin(angle), -0.68f), out ring[i]);
            }
            context.DrawGeometry(null, Ring, Polygon(ring, true));

            Span<Point> corners = stackalloc Point[4];
            foreach (Face face in Faces)
            {
                if (!ProjectFace(camera, projection, face, corners))
                {
                    continue;
                }

                context.DrawGeometry(new ImmutableSolidColorBrush(face.Color), null, Polygon(corners, true));
                _ = projection.TryProject(face.Normal * HalfFace, out Point center);
                float alignment = Vector3.Dot(-Vector3.Normalize(camera.Look), face.Normal);
                Text(context, face.Label, center, 11 + (10 * Math.Sqrt(alignment)), Colors.White);
            }
        }

        internal static Face? PickFace(ViewportCamera camera, Point point)
        {
            ViewportProjection projection = GizmoProjection(camera, CubeSize);
            Span<Point> corners = stackalloc Point[4];
            foreach (Face face in Faces)
            {
                if (!ProjectFace(camera, projection, face, corners))
                {
                    continue;
                }

                bool inside = true;
                for (int i = 0; i < corners.Length; i++)
                {
                    Point a = corners[i];
                    Vector edge = corners[(i + 1) % corners.Length] - a;
                    Vector offset = point - a;
                    if ((edge.X * offset.Y) - (edge.Y * offset.X) < 0)
                    {
                        inside = false;
                        break;
                    }
                }
                if (inside)
                {
                    return face;
                }
            }
            return null;
        }

        private static ViewportProjection GizmoProjection(ViewportCamera camera, int size)
        {
            Vector3 look = Vector3.Normalize(camera.Look);
            return new ViewportProjection(-look * 5, look, camera.Up, new Size(size, size), 45, 3.1, 0.1, 20);
        }

        private static bool ProjectFace(ViewportCamera camera, ViewportProjection projection, Face face, Span<Point> corners)
        {
            if (Vector3.Dot(face.Normal, camera.Look) >= 0)
            {
                return false;
            }

            Vector3 center = face.Normal * HalfFace;
            Vector3 right = Vector3.Cross(face.Up, face.Normal) * HalfFace;
            Vector3 up = face.Up * HalfFace;
            _ = projection.TryProject(center - right + up, out corners[0]);
            _ = projection.TryProject(center + right + up, out corners[1]);
            _ = projection.TryProject(center + right - up, out corners[2]);
            _ = projection.TryProject(center - right - up, out corners[3]);
            return true;
        }

        private static StreamGeometry Polygon(ReadOnlySpan<Point> points, bool closed)
        {
            StreamGeometry geometry = new();
            using StreamGeometryContext path = geometry.Open();
            path.BeginFigure(points[0], true);
            for (int i = 1; i < points.Length; i++)
            {
                path.LineTo(points[i]);
            }

            path.EndFigure(closed);
            return geometry;
        }

        private static void Text(DrawingContext context, string value, Point center, double size, Color color)
        {
            FormattedText text = new(value, CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
                new Typeface(FontFamily.Default, FontStyle.Normal, FontWeight.Bold), size, new ImmutableSolidColorBrush(color));
            context.DrawText(text, new Point(center.X - (text.Width / 2), center.Y - (text.Height / 2)));
        }
    }
}
