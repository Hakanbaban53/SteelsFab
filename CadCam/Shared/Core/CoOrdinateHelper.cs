using System;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam
{
    public class CoOrdinateHelper
    {
        private double double_0 = 1.0;

        private PointF pointF_0;

        private RectangleF rectangleF_0;

        private PointF pointF_1;

        private RectangleF rectangleF_1;

        [field: CompilerGenerated]
        public CommonCanvas CurrentCanvas { [CompilerGenerated]
            get; [CompilerGenerated]
            set; }

        public double CurrentHitWidth => GetHitWidth(4.0);

        public double CurrentSnapHitWidth => GetHitWidth(7.0);

        private double GetHitWidth(double pixels)
        {
            CommonCanvas canvas = CurrentCanvas;
            if (canvas == null)
            {
                return pixels;
            }
            // Read the Avalonia view scale on the UI thread.
            double scale = 1.0;
            Avalonia.Threading.Dispatcher.UIThread.EnsureUIThreadSync(() => scale = canvas.DirectXCanvas?.CanvasD2D.ViewScale ?? 1f);
            return pixels / scale;
        }

        public double UnitPerPixel { get; private set; } = 1.0;

        public int ZoomingFactorInPercentage { get; set; } = 100;

        public CoOrdinateHelper()
        {
        }

        public CoOrdinateHelper(CommonCanvas wpfcommonCanvas1)
        {
            CurrentCanvas = wpfcommonCanvas1;
        }

        public void ZoomIn()
        {
            if (ZoomingFactorInPercentage <= 50)
            {
                ZoomingFactorInPercentage += 10;
            }
            else
            {
                ZoomingFactorInPercentage += 50;
            }
            ZoomPercentage(ZoomingFactorInPercentage);
        }

        public void ZoomWindow()
        {
            RectangleF viewRectangle = GetViewRectangle();
            if (!(double_0 - 0.4000000059604645 < 0.4000000059604645))
            {
                double_0 -= 0.4000000059604645;
                method_0();
            }
        }

        public void ZoomOut()
        {
            if (ZoomingFactorInPercentage >= 20)
            {
                if (ZoomingFactorInPercentage - 50 < 50)
                {
                    ZoomingFactorInPercentage -= 10;
                }
                else
                {
                    ZoomingFactorInPercentage -= 50;
                }
                ZoomPercentage(ZoomingFactorInPercentage);
            }
        }

        public void ZoomPercentage(int int1)
        {
            RectangleF viewRectangle = GetViewRectangle();
            double double_ = 100.0 / int1 - double_0;
            double_0 = 100.0 / int1;
            method_0();
        }

        public void ZoomBy(double double2)
        {
            double_0 += double2;
            if (double_0 <= 0.20000000298023224)
            {
                double_0 = 0.20000000298023224;
            }
            if (double_0 >= 15.0)
            {
                double_0 = 15.0;
            }
        }

        private static void method_0()
        {
        }

        public void ZoomNormal()
        {
            double_0 = 1.0;
            ZoomingFactorInPercentage = 100;
            pointF_0 = new PointF(0.0, 0.0);
            pointF_1 = new PointF(0.0, 0.0);
        }

        public double ToUnitX(double double2)
        {
            return double2 * double_0;
        }

        public double ToUnitY(double double2)
        {
            return double2 * double_0;
        }

        public static UnitPoint ToUnit(PointF pointF2)
        {
            double x = pointF2.X;
            double num = 0.0 - pointF2.Y;
            return new UnitPoint(x, num);
        }

        public RectangleF GetViewRectangle()
        {
            return new RectangleF(ToUnit(rectangleF_0.Location).Point, new SizeF(ToUnitX(rectangleF_0.Size.Width), 0.0 - ToUnitY(rectangleF_0.Size.Height)));
        }

        public void SetInitialRectangle(RectangleF rectangleF2)
        {
            rectangleF_0 = rectangleF2;
        }

        public void SetUnitRectangle(RectangleF rectangleF2)
        {
            if (rectangleF2.IsEmpty)
            {
                rectangleF2 = rectangleF_0;
            }
            PointF pointF = default;
            SizeF sizeF_ = default;
            if (rectangleF2.Left > rectangleF2.Right)
            {
                pointF.X = rectangleF2.Right;
                sizeF_.Width = rectangleF2.Left - rectangleF2.Right;
            }
            else
            {
                pointF.X = rectangleF2.Left;
                sizeF_.Width = rectangleF2.Right - rectangleF2.Left;
            }
            if (rectangleF2.Top > rectangleF2.Bottom)
            {
                pointF.Y = rectangleF2.Top;
                sizeF_.Height = rectangleF2.Top - rectangleF2.Bottom;
            }
            else
            {
                pointF.Y = rectangleF2.Bottom;
                sizeF_.Height = rectangleF2.Top - rectangleF2.Bottom;
            }
            rectangleF_1 = new RectangleF(pointF, sizeF_);
            UnitPerPixel = 0.0;
            double num = Math.Abs(GeometryMath.SafeRatio(rectangleF_1.Width, rectangleF_0.Width));
            double num2 = Math.Abs(GeometryMath.SafeRatio(rectangleF_1.Height, rectangleF_0.Height));
            if (num > num2)
            {
                UnitPerPixel = num;
                rectangleF_1.Height = rectangleF_0.Height * UnitPerPixel;
            }
            else
            {
                UnitPerPixel = num2;
                rectangleF_1.Width = rectangleF_0.Width * UnitPerPixel;
            }
        }

        public void SetUnitRectangle(RectangleF rectangleF2, int int1, int int2)
        {
            if (rectangleF2.IsEmpty)
            {
                rectangleF2 = rectangleF_0;
            }
            PointF pointF = default;
            SizeF sizeF_ = default;
            if (rectangleF2.Left > rectangleF2.Right)
            {
                pointF.X = rectangleF2.Right;
                sizeF_.Width = rectangleF2.Left - rectangleF2.Right;
            }
            else
            {
                pointF.X = rectangleF2.Left;
                sizeF_.Width = rectangleF2.Right - rectangleF2.Left;
            }
            if (rectangleF2.Top > rectangleF2.Bottom)
            {
                pointF.Y = rectangleF2.Top;
                sizeF_.Height = rectangleF2.Top - rectangleF2.Bottom;
            }
            else
            {
                pointF.Y = rectangleF2.Bottom;
                sizeF_.Height = rectangleF2.Top - rectangleF2.Bottom;
            }
            rectangleF_1 = new RectangleF(pointF, sizeF_);
            UnitPerPixel = 0.0;
            double num = Math.Abs(GeometryMath.SafeRatio(rectangleF_1.Width, int2));
            double num2 = Math.Abs(GeometryMath.SafeRatio(rectangleF_1.Height, int1));
            if (num > num2)
            {
                UnitPerPixel = num;
                rectangleF_1.Height = rectangleF_0.Height * UnitPerPixel;
            }
            else
            {
                UnitPerPixel = num2;
                rectangleF_1.Width = rectangleF_0.Width * UnitPerPixel;
            }
            rectangleF_1 = new RectangleF(rectangleF_1.X, rectangleF_1.Y, rectangleF_1.Width, 0.0 - rectangleF_1.Height);
        }

        internal RectangleF method_1()
        {
            return rectangleF_0;
        }

        public void Reset()
        {
            ZoomNormal();
            RectangleF rectangleF = method_1();
            SetUnitRectangle(new RectangleF((0.0 - rectangleF.Width) / 2.0, (0.0 - rectangleF.Height) / 2.0, rectangleF.Width, rectangleF.Height));
        }

        public double GetHitWidth()
        {
            return CurrentHitWidth;
        }
    }
}
