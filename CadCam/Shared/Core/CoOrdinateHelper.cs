using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class CoOrdinateHelper
    {
        private double value = 1.0;

        private RectangleF screenRectangle;

        private RectangleF unitRectangle;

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
        }

        public void ZoomBy(double zoomDelta)
        {
            value += zoomDelta;
            if (value <= 0.20000000298023224)
            {
                value = 0.20000000298023224;
            }
            if (value >= 15.0)
            {
                value = 15.0;
            }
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
            return new RectangleF(ToUnit(screenRectangle.Location).Point, new SizeF(ToUnitX(screenRectangle.Size.Width), 0.0 - ToUnitY(screenRectangle.Size.Height)));
        }

        public void SetInitialRectangle(RectangleF rectangleF)
        {
            screenRectangle = rectangleF;
        }

        public void SetUnitRectangle(RectangleF area)
        {
            if (area.IsEmpty)
            {
                area = screenRectangle;
            }
            PointF pointF = default;
            SizeF sizeF = default;
            if (area.Left > area.Right)
            {
                pointF.X = area.Right;
                sizeF.Width = area.Left - area.Right;
            }
            else
            {
                pointF.X = area.Left;
                sizeF.Width = area.Right - area.Left;
            }
            if (area.Top > area.Bottom)
            {
                pointF.Y = area.Top;
                sizeF.Height = area.Top - area.Bottom;
            }
            else
            {
                pointF.Y = area.Bottom;
                sizeF.Height = area.Top - area.Bottom;
            }
            unitRectangle = new RectangleF(pointF, sizeF);
            UnitPerPixel = 0.0;
            double num = Math.Abs(GeometryMath.SafeRatio(unitRectangle.Width, screenRectangle.Width));
            double unitPerPixel = Math.Abs(GeometryMath.SafeRatio(unitRectangle.Height, screenRectangle.Height));
            if (num > unitPerPixel)
            {
                UnitPerPixel = num;
                unitRectangle.Height = screenRectangle.Height * UnitPerPixel;
            }
            else
            {
                UnitPerPixel = unitPerPixel;
                unitRectangle.Width = screenRectangle.Width * UnitPerPixel;
            }
        }

        public void SetUnitRectangle(RectangleF area, int firstDenominator, int secondDenominator)
        {
            if (area.IsEmpty)
            {
                area = screenRectangle;
            }
            PointF pointF = default;
            SizeF sizeF = default;
            if (area.Left > area.Right)
            {
                pointF.X = area.Right;
                sizeF.Width = area.Left - area.Right;
            }
            else
            {
                pointF.X = area.Left;
                sizeF.Width = area.Right - area.Left;
            }
            if (area.Top > area.Bottom)
            {
                pointF.Y = area.Top;
                sizeF.Height = area.Top - area.Bottom;
            }
            else
            {
                pointF.Y = area.Bottom;
                sizeF.Height = area.Top - area.Bottom;
            }
            unitRectangle = new RectangleF(pointF, sizeF);
            UnitPerPixel = 0.0;
            double num = Math.Abs(GeometryMath.SafeRatio(unitRectangle.Width, secondDenominator));
            double unitPerPixel = Math.Abs(GeometryMath.SafeRatio(unitRectangle.Height, firstDenominator));
            if (num > unitPerPixel)
            {
                UnitPerPixel = num;
                unitRectangle.Height = screenRectangle.Height * UnitPerPixel;
            }
            else
            {
                UnitPerPixel = unitPerPixel;
                unitRectangle.Width = screenRectangle.Width * UnitPerPixel;
            }
            unitRectangle = new RectangleF(unitRectangle.X, unitRectangle.Y, unitRectangle.Width, 0.0 - unitRectangle.Height);
        }

        internal RectangleF GetBounds()
        {
            return screenRectangle;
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
