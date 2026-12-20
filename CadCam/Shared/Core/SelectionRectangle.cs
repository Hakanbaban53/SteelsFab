using System;
using Avalonia.Media;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam
{
    public class SelectionRectangle(UnitPoint unitPoint_2)
    {
        private UnitPoint unitPoint_0 = unitPoint_2;

        private UnitPoint unitPoint_1 = unitPoint_2;

        public UnitPoint StartPoint
        {
            get => unitPoint_0; set => unitPoint_0 = value;
        }

        public UnitPoint EndPoint
        {
            get => unitPoint_1; set => unitPoint_1 = value;
        }

        public CommonEnums.SelectionRectangleType Type
        {
            get
            {
                if (!unitPoint_0.IsNullOrEmpty() && !unitPoint_1.IsNullOrEmpty())
                {
                    return !(unitPoint_0.XWhole > unitPoint_1.XWhole)
                        ? CommonEnums.SelectionRectangleType.LeftToRight
                        : CommonEnums.SelectionRectangleType.RightToLeft;
                }
                return CommonEnums.SelectionRectangleType.LeftToRight;
            }
        }

        public void Reset()
        {
            unitPoint_1 = UnitPoint.Empty;
        }

        public void SetMousePoint(UnitPoint unitPoint_2)
        {
            unitPoint_1 = unitPoint_2;
        }

        internal Avalonia.Rect DrawingBounds
        {
            get
            {
                PointF start = unitPoint_0.Point;
                PointF end = unitPoint_1.Point;
                return new Avalonia.Rect(Math.Min(start.X, end.X), Math.Min(start.Y, end.Y),
                    Math.Abs(end.X - start.X), Math.Abs(end.Y - start.Y));
            }
        }

        internal void Draw(DrawingContext context, IBrush brush, float strokeWidth)
        {
            IDashStyle dash = Type == CommonEnums.SelectionRectangleType.RightToLeft ? DashStyle.Dash : null;
            context.DrawGeometry(null, new Pen(brush, strokeWidth, dash),
                new RectangleGeometry(DrawingBounds));
        }

        public RectangleF ScreenRect()
        {
            double double_ = Math.Min(unitPoint_0.X, unitPoint_1.X);
            double double_2 = Math.Min(unitPoint_0.Y, unitPoint_1.Y);
            double num = Math.Abs(unitPoint_0.X - unitPoint_1.X);
            double num2 = Math.Abs(unitPoint_0.Y - unitPoint_1.Y);
            if (unitPoint_1 == UnitPoint.Empty)
            {
                return RectangleF.Empty;
            }
            return !(num <= 0.0) && num2 > 0.0 ? new RectangleF(double_, double_2, num, num2) : RectangleF.Empty;
        }

        public RectangleF Selection()
        {
            return ScreenRect();
        }
    }
}
