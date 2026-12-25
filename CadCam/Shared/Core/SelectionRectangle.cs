using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System;
using Avalonia.Media;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class SelectionRectangle(UnitPoint point)
    {
        private UnitPoint startPoint = point;

        private UnitPoint endPoint = point;

        public UnitPoint StartPoint
        {
            get => startPoint; set => startPoint = value;
        }

        public UnitPoint EndPoint
        {
            get => endPoint; set => endPoint = value;
        }

        public CommonEnums.SelectionRectangleType Type => !startPoint.IsNullOrEmpty() && !endPoint.IsNullOrEmpty()
                    ? !(startPoint.XWhole > endPoint.XWhole)
                        ? CommonEnums.SelectionRectangleType.LeftToRight
                        : CommonEnums.SelectionRectangleType.RightToLeft
                    : CommonEnums.SelectionRectangleType.LeftToRight;

        public void Reset()
        {
            endPoint = UnitPoint.Empty;
        }

        public void SetMousePoint(UnitPoint point)
        {
            endPoint = point;
        }

        internal Avalonia.Rect DrawingBounds
        {
            get
            {
                PointF start = startPoint.Point;
                PointF end = endPoint.Point;
                return new Avalonia.Rect(Math.Min(start.X, end.X), Math.Min(start.Y, end.Y),
                    Math.Abs(end.X - start.X), Math.Abs(end.Y - start.Y));
            }
        }

        internal void Draw(DrawingContext context, IBrush brush, float strokeWidth)
        {
            IDashStyle? dash = Type == CommonEnums.SelectionRectangleType.RightToLeft ? DashStyle.Dash : null;
            context.DrawGeometry(null, new Pen(brush, strokeWidth, dash),
                new RectangleGeometry(DrawingBounds));
        }

        public RectangleF ScreenRect()
        {
            double left = Math.Min(startPoint.X, endPoint.X);
            double top = Math.Min(startPoint.Y, endPoint.Y);
            double width = Math.Abs(startPoint.X - endPoint.X);
            double height = Math.Abs(startPoint.Y - endPoint.Y);
            return endPoint == UnitPoint.Empty
                ? RectangleF.Empty
                : !(width <= 0.0) && height > 0.0 ? new RectangleF(left, top, width, height) : RectangleF.Empty;
        }

        public RectangleF Selection()
        {
            return ScreenRect();
        }
    }
}
