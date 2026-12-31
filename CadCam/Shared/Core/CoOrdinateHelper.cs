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

        // Allow a near miss without widening geometry tolerances or the snap aperture.
        public double CurrentHitWidth => GetHitWidth(6.0);

        public double CurrentSnapHitWidth => GetHitWidth(7.0);

        /// <summary>The nearest point of the drawing grid step that suits the zoom: 1, 2 or 5 per decade, at least 5 pixels wide.</summary>
        public UnitPoint SnapToGrid(UnitPoint point)
        {
            double step = GridInterval(GetHitWidth(5.0, inDevicePixels: true));
            return new UnitPoint(Math.Round(point.X / step) * step, Math.Round(point.Y / step) * step);
        }

        /// <summary>The smallest step of the 1, 2, 5 sequence that is not below the given size.</summary>
        internal static double GridInterval(double minimum)
        {
            double decade = Math.Pow(10, Math.Floor(Math.Log10(minimum)));
            return (minimum <= decade ? 1 : minimum <= 2 * decade ? 2 : minimum <= 5 * decade ? 5 : 10) * decade;
        }

        /// <summary>A size on the screen in drawing units. Dense screens have more device pixels in the same width.</summary>
        private double GetHitWidth(double pixels, bool inDevicePixels = false)
        {
            CommonCanvas? canvas = CurrentCanvas;
            if (canvas == null)
            {
                return pixels;
            }
            // Read the Avalonia view scale on the UI thread.
            double scale = 1.0;
            Avalonia.Threading.Dispatcher.UIThread.EnsureUIThreadSync(() => scale = canvas.DirectXCanvas?.CanvasD2D is { } surface
                ? surface.ViewScale / (inDevicePixels ? 1 : surface.CanvasRenderTarget.Density) : 1);
            return pixels / scale;
        }

        public double UnitPerPixel { get; private set; } = 1.0;

        public int ZoomingFactorInPercentage { get; set; } = 100;

        public CoOrdinateHelper()
        {
        }

        public CoOrdinateHelper(CommonCanvas commonCanvas)
        {
            CurrentCanvas = commonCanvas;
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

        public static UnitPoint ToUnit(PointF pointF)
        {
            double x = pointF.X;
            double num = 0.0 - pointF.Y;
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
