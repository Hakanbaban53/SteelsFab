using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Numerics;
using RectangleF = SteelsFab.CadCam.Shared.Graphics.Geometry.RectangleF;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class CanvasViewport
    {
        private const float MinScale = 0.001f;
        internal const float MaxScale = 25000f;

        internal static bool IsValidScale(float scale)
        {
            return scale > 0f && !float.IsInfinity(scale) && !float.IsInfinity(1f / scale);
        }

        internal static Matrix3x2 Zoom(Matrix3x2 view, Vector2 pointer, float percent)
        {
            float ratio = percent / 100f;
            return ScaleAt(view, pointer, pointer, ratio > 0f ? 1f + ratio : 1f / (1f - ratio));
        }

        internal static Matrix3x2 ScaleAt(Matrix3x2 view, Vector2 from, Vector2 to, float factor)
        {
            float scale = ClampScale(view.M11 * factor);
            Vector2 anchor = ToDrawingPoint(view, from);
            return new Matrix3x2(scale, 0f, 0f, scale, to.X - (anchor.X * scale), to.Y + (anchor.Y * scale));
        }

        internal static Matrix3x2? Fit(RectangleF bounds, int width, int height)
        {
            if (!double.IsFinite(bounds.Width) || !double.IsFinite(bounds.Height) || bounds.Width <= 0.0 || bounds.Height <= 0.0 || width <= 0 || height <= 0)
            {
                return null;
            }

            double horizontalPadding = Math.Min(100, width * 0.25);
            double verticalPadding = Math.Min(100, height * 0.25);
            float scale = ClampScale((float)Math.Min((width - horizontalPadding) / bounds.Width, (height - verticalPadding) / bounds.Height));
            UnitPoint center = RectangleHelper.RectangleCenterPoint(bounds);
            return new Matrix3x2(scale, 0f, 0f, scale,
                (float)((width / 2) - (center.X * scale)), (float)((height / 2) + (center.Y * scale)));
        }

        internal static Vector2 ToDrawingPoint(Matrix3x2 view, Vector2 point)
        {
            if (!Matrix3x2.Invert(view, out Matrix3x2 inverse))
            {
                return new Vector2(point.X, -point.Y);
            }

            Vector2 drawingPoint = Vector2.Transform(point, inverse);
            return new Vector2(drawingPoint.X, -drawingPoint.Y);
        }

        internal static Vector2 ToScreenPoint(Matrix3x2 view, Vector2 point)
        {
            return Vector2.Transform(new Vector2(point.X, -point.Y), view);
        }

        internal static RectangleF VisibleBounds(Matrix3x2 view, int width, int height)
        {
            Vector2 lowerLeft = ToDrawingPoint(view, new Vector2(0, height));
            Vector2 upperRight = ToDrawingPoint(view, new Vector2(width, 0));
            return new RectangleF(lowerLeft.X, lowerLeft.Y, Math.Abs(upperRight.X - lowerLeft.X), Math.Abs(upperRight.Y - lowerLeft.Y));
        }

        private static float ClampScale(float scale)
        {
            return Math.Clamp(scale, MinScale, MaxScale);
        }
    }
}
