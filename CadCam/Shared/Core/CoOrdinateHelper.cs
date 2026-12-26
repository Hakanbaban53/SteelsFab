using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class CoOrdinateHelper
    {
        private double value = 1.0;

        private RectangleF rectangleF3;

        private RectangleF rectangleF4;

        public CommonCanvas? CurrentCanvas { get; set; }

        public double CurrentHitWidth => GetHitWidth(4.0);

        public double CurrentSnapHitWidth => GetHitWidth(7.0);

        private double GetHitWidth(double pixels)
        {
            CommonCanvas? canvas = CurrentCanvas;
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
            _ = GetViewRectangle();
            if (!(value - 0.4000000059604645 < 0.4000000059604645))
            {
                value -= 0.4000000059604645;
                ResetCache();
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

        public void ZoomPercentage(int zoomingFactorInPercentage)
        {
            _ = GetViewRectangle();
            _ = (100.0 / zoomingFactorInPercentage) - value;
            value = 100.0 / zoomingFactorInPercentage;
            ResetCache();
        }

        public void ZoomBy(double double2)
        {
            value += double2;
            if (value <= 0.20000000298023224)
            {
                value = 0.20000000298023224;
            }
            if (value >= 15.0)
            {
                value = 15.0;
            }
        }

        private static void ResetCache()
        {
        }

        public void ZoomNormal()
        {
            value = 1.0;
            ZoomingFactorInPercentage = 100;
        }

        public double ToUnitX(double width)
        {
            return width * value;
        }

        public double ToUnitY(double height)
        {
            return height * value;
        }

        public static UnitPoint ToUnit(PointF pointF2)
        {
            double x = pointF2.X;
            double num = 0.0 - pointF2.Y;
            return new UnitPoint(x, num);
        }

        public RectangleF GetViewRectangle()
        {
            return new RectangleF(ToUnit(rectangleF3.Location).Point, new SizeF(ToUnitX(rectangleF3.Size.Width), 0.0 - ToUnitY(rectangleF3.Size.Height)));
        }

        public void SetInitialRectangle(RectangleF rectangleF2)
        {
            rectangleF3 = rectangleF2;
        }

        public void SetUnitRectangle(RectangleF rectangleF2)
        {
            if (rectangleF2.IsEmpty)
            {
                rectangleF2 = rectangleF3;
            }
            PointF pointF = default;
            SizeF sizeF = default;
            if (rectangleF2.Left > rectangleF2.Right)
            {
                pointF.X = rectangleF2.Right;
                sizeF.Width = rectangleF2.Left - rectangleF2.Right;
            }
            else
            {
                pointF.X = rectangleF2.Left;
                sizeF.Width = rectangleF2.Right - rectangleF2.Left;
            }
            if (rectangleF2.Top > rectangleF2.Bottom)
            {
                pointF.Y = rectangleF2.Top;
                sizeF.Height = rectangleF2.Top - rectangleF2.Bottom;
            }
            else
            {
                pointF.Y = rectangleF2.Bottom;
                sizeF.Height = rectangleF2.Top - rectangleF2.Bottom;
            }
            rectangleF4 = new RectangleF(pointF, sizeF);
            UnitPerPixel = 0.0;
            double num = Math.Abs(GeometryMath.SafeRatio(rectangleF4.Width, rectangleF3.Width));
            double unitPerPixel = Math.Abs(GeometryMath.SafeRatio(rectangleF4.Height, rectangleF3.Height));
            if (num > unitPerPixel)
            {
                UnitPerPixel = num;
                rectangleF4.Height = rectangleF3.Height * UnitPerPixel;
            }
            else
            {
                UnitPerPixel = unitPerPixel;
                rectangleF4.Width = rectangleF3.Width * UnitPerPixel;
            }
        }

        public void SetUnitRectangle(RectangleF rectangleF2, int firstDenominator, int secondDenominator)
        {
            if (rectangleF2.IsEmpty)
            {
                rectangleF2 = rectangleF3;
            }
            PointF pointF = default;
            SizeF sizeF = default;
            if (rectangleF2.Left > rectangleF2.Right)
            {
                pointF.X = rectangleF2.Right;
                sizeF.Width = rectangleF2.Left - rectangleF2.Right;
            }
            else
            {
                pointF.X = rectangleF2.Left;
                sizeF.Width = rectangleF2.Right - rectangleF2.Left;
            }
            if (rectangleF2.Top > rectangleF2.Bottom)
            {
                pointF.Y = rectangleF2.Top;
                sizeF.Height = rectangleF2.Top - rectangleF2.Bottom;
            }
            else
            {
                pointF.Y = rectangleF2.Bottom;
                sizeF.Height = rectangleF2.Top - rectangleF2.Bottom;
            }
            rectangleF4 = new RectangleF(pointF, sizeF);
            UnitPerPixel = 0.0;
            double num = Math.Abs(GeometryMath.SafeRatio(rectangleF4.Width, secondDenominator));
            double unitPerPixel = Math.Abs(GeometryMath.SafeRatio(rectangleF4.Height, firstDenominator));
            if (num > unitPerPixel)
            {
                UnitPerPixel = num;
                rectangleF4.Height = rectangleF3.Height * UnitPerPixel;
            }
            else
            {
                UnitPerPixel = unitPerPixel;
                rectangleF4.Width = rectangleF3.Width * UnitPerPixel;
            }
            rectangleF4 = new RectangleF(rectangleF4.X, rectangleF4.Y, rectangleF4.Width, 0.0 - rectangleF4.Height);
        }

        internal RectangleF GetBounds()
        {
            return rectangleF3;
        }

        public void Reset()
        {
            ZoomNormal();
            RectangleF rectangleF = GetBounds();
            SetUnitRectangle(new RectangleF((0.0 - rectangleF.Width) / 2.0, (0.0 - rectangleF.Height) / 2.0, rectangleF.Width, rectangleF.Height));
        }

        public double GetHitWidth()
        {
            return CurrentHitWidth;
        }
    }
}
