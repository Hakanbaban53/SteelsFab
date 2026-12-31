using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.IO;
using System.Linq;
using Avalonia.Media.Imaging;

namespace SteelsFab.CadCam.Shared.Core
{
    internal sealed class ImageParameter : IShapeParameter, IDisposable
    {
        private double _OldOpacity = -1.0;

        public string FilePath { get; private set; }

        public string FileName { get; private set; }

        public RectangleF FixedBoundingRectangle { get; private set; }

        public RectangleTool DisplayBoundingRectangle { get; private set; }

        [NonSerialized]
        private byte[]? imageData;

        [NonSerialized]
        private Bitmap? canvasImage;

        public double Opacity { get; private set; }

        public double RotationAngle { get; private set; } = double.NaN;

        internal Bitmap? CanvasImage
        {
            get
            {
                if (canvasImage == null && (imageData != null || File.Exists(FilePath)))
                {
                    imageData ??= File.ReadAllBytes(FilePath);
                    using MemoryStream stream = new(imageData, writable: false);
                    canvasImage = new Bitmap(stream);
                }
                return canvasImage;
            }
        }

        public override UnitPoint[] Points
        {
            get => DisplayBoundingRectangle.ShapeParam.Points; set => DisplayBoundingRectangle.ShapeParam.Points = value;
        }

        public ImageParameter(string filePath, RectangleF boundingRectangle)
        {
            Opacity = 1.0;
            RotationAngle = 0.0;
            FileName = Path.GetFileName(filePath);
            FilePath = filePath;
            FixedBoundingRectangle = boundingRectangle;
            DisplayBoundingRectangle = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(boundingRectangle.Location), boundingRectangle.Width, boundingRectangle.Height));
            imageData = File.ReadAllBytes(filePath);
            using MemoryStream stream = new(imageData, writable: false);
            canvasImage = new Bitmap(stream);
        }

        private ImageParameter(ImageParameter source)
        {
            Opacity = source.Opacity;
            RotationAngle = source.RotationAngle;
            FileName = source.FileName;
            FilePath = source.FilePath;
            FixedBoundingRectangle = source.FixedBoundingRectangle;
            DisplayBoundingRectangle = (RectangleTool)source.DisplayBoundingRectangle.Clone();
            imageData = source.imageData;
        }

        public override void ChangeParameterOrder()
        {
        }

        public override void SetPoint(int pointToChange, UnitPoint point)
        {
        }

        public override void AddOffset(UnitPoint offset)
        {
            MoveFixedBoundingRectangle(offset);
            DisplayBoundingRectangle.Move(offset);
        }

        public void Scale(double xFactor, double yFactor)
        {
            double scaledX = FixedBoundingRectangle.X * xFactor;
            double scaledY = FixedBoundingRectangle.Y * yFactor;
            double scaledWidth = FixedBoundingRectangle.Width * xFactor;
            double scaledHeight = FixedBoundingRectangle.Height * yFactor;
            FixedBoundingRectangle = new RectangleF(scaledX, scaledY, scaledWidth, scaledHeight);
            DisplayBoundingRectangle.ShapeParam.Points = [.. DisplayBoundingRectangle.ShapeParam.Points.Select(pt => PointHelper.GetScaledPoint(pt, xFactor, yFactor))];
        }

        public void Scale(UnitPoint refPoint, double xFactor, double yFactor)
        {
            UnitPoint scaledPoint = PointHelper.GetScaledPoint(refPoint, new UnitPoint(FixedBoundingRectangle.Location), xFactor, yFactor);
            double scaledWidth = FixedBoundingRectangle.Width * xFactor;
            double scaledHeight = FixedBoundingRectangle.Height * yFactor;
            FixedBoundingRectangle = new RectangleF(scaledPoint.XWhole, scaledPoint.YWhole, scaledWidth, scaledHeight);
            DisplayBoundingRectangle.ShapeParam.Points = [.. DisplayBoundingRectangle.ShapeParam.Points.Select(pt => PointHelper.GetScaledPoint(refPoint, pt, xFactor, yFactor))];
        }

        public void Rotate(double degree, UnitPoint referencePoint)
        {
            RotationAngle -= degree;
            DisplayBoundingRectangle.RotateShape(degree, referencePoint);
            UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(DisplayBoundingRectangle.GetRectangle());
            UnitPoint otherUnitPoint = RectangleHelper.RectangleCenterPoint(FixedBoundingRectangle);
            UnitPoint offset = unitPoint - otherUnitPoint;
            MoveFixedBoundingRectangle(offset);
        }

        public void ResetOpacity()
        {
            if (_OldOpacity != -1.0)
            {
                Opacity = _OldOpacity;
                _OldOpacity = -1.0;
                SetDirty(isDirty: true);
            }
        }

        public void UpdateOpacity(double opacity)
        {
            if (_OldOpacity == -1.0)
            {
                _OldOpacity = Opacity;
            }
            Opacity = opacity;
            SetDirty(isDirty: true);
        }

        public void CommitOpacity()
        {
            _OldOpacity = -1.0;
        }

        public override IShapeParameter CloneParameter()
        {
            ImageParameter imageParameter = new(this);
            CloneExtraPropertiesTo(imageParameter);
            return imageParameter;
        }

        private void MoveFixedBoundingRectangle(UnitPoint offset)
        {
            double movedX = FixedBoundingRectangle.X + offset.X;
            double movedY = FixedBoundingRectangle.Y + offset.Y;
            FixedBoundingRectangle = new RectangleF(movedX, movedY, FixedBoundingRectangle.Width, FixedBoundingRectangle.Height);
            SetDirty(isDirty: true);
        }

        public void Dispose()
        {
            ReleaseBitmap();
            GC.SuppressFinalize(this);
        }

        private void ReleaseBitmap()
        {
            canvasImage?.Dispose();
            canvasImage = null;
            imageData = null;
        }

        ~ImageParameter()
        {
            ReleaseBitmap();
        }
    }
}
