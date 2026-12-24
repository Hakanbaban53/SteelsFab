using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using System.IO;
using System.Linq;
using Avalonia.Media.Imaging;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.Core
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal sealed class ImageParameter : IShapeParameter, IDisposable
    {
        [ProtoMember(1)]
        private double _OldOpacity = -1.0;

        [ProtoMember(2)]
        private double _Opacity;

        [ProtoMember(3)]
        private double _RotationAngle = double.NaN;

        [ProtoMember(4)]
        private string _FilePath { get; set; }

        [ProtoMember(5)]
        private string _FileName { get; set; }

        [ProtoMember(6)]
        private RectangleF _FixedBoundingRectangle { get; set; }

        [ProtoMember(7, AsReference = true)]
        private RectangleTool _DisplayBoundingRectangle { get; set; }

        [NonSerialized]
        private byte[]? imageData;

        [NonSerialized]
        private Bitmap? canvasImage;

        public double Opacity => _Opacity;

        public double RotationAngle => _RotationAngle;

        public string FilePath => _FilePath;

        public string FileName => _FileName;

        public RectangleF FixedBoundingRectangle => _FixedBoundingRectangle;

        public RectangleTool DisplayBoundingRectangle => _DisplayBoundingRectangle;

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
            get => _DisplayBoundingRectangle.ShapeParam.Points; set => _DisplayBoundingRectangle.ShapeParam.Points = value;
        }

        public ImageParameter(string filePath, RectangleF boundingRectangle)
        {
            _Opacity = 1.0;
            _RotationAngle = 0.0;
            _FileName = Path.GetFileName(filePath);
            _FilePath = filePath;
            _FixedBoundingRectangle = boundingRectangle;
            _DisplayBoundingRectangle = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(boundingRectangle.Location), boundingRectangle.Width, boundingRectangle.Height));
            imageData = File.ReadAllBytes(filePath);
            using MemoryStream stream = new(imageData, writable: false);
            canvasImage = new Bitmap(stream);
        }

        private ImageParameter(ImageParameter source)
        {
            _Opacity = source._Opacity;
            _RotationAngle = source._RotationAngle;
            _FileName = source._FileName;
            _FilePath = source._FilePath;
            _FixedBoundingRectangle = source._FixedBoundingRectangle;
            _DisplayBoundingRectangle = (RectangleTool)source._DisplayBoundingRectangle.Clone();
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
            _DisplayBoundingRectangle.Move(offset);
        }

        public void Scale(double xFactor, double yFactor)
        {
            double double_ = _FixedBoundingRectangle.X * xFactor;
            double double_2 = _FixedBoundingRectangle.Y * yFactor;
            double double_3 = _FixedBoundingRectangle.Width * xFactor;
            double double_4 = _FixedBoundingRectangle.Height * yFactor;
            _FixedBoundingRectangle = new RectangleF(double_, double_2, double_3, double_4);
            _DisplayBoundingRectangle.ShapeParam.Points = [.. _DisplayBoundingRectangle.ShapeParam.Points.Select(pt => PointHelper.GetScaledPoint(pt, xFactor, yFactor))];
        }

        public void Scale(UnitPoint refPoint, double xFactor, double yFactor)
        {
            UnitPoint scaledPoint = PointHelper.GetScaledPoint(refPoint, new UnitPoint(_FixedBoundingRectangle.Location), xFactor, yFactor);
            double double_ = _FixedBoundingRectangle.Width * xFactor;
            double double_2 = _FixedBoundingRectangle.Height * yFactor;
            _FixedBoundingRectangle = new RectangleF(scaledPoint.XWhole, scaledPoint.YWhole, double_, double_2);
            _DisplayBoundingRectangle.ShapeParam.Points = [.. _DisplayBoundingRectangle.ShapeParam.Points.Select(pt => PointHelper.GetScaledPoint(refPoint, pt, xFactor, yFactor))];
        }

        public void Rotate(double degree, UnitPoint referencePoint)
        {
            _RotationAngle -= degree;
            _DisplayBoundingRectangle.RotateShape(degree, referencePoint);
            UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(_DisplayBoundingRectangle.GetRectangle());
            UnitPoint unitPoint2 = RectangleHelper.RectangleCenterPoint(FixedBoundingRectangle);
            UnitPoint offset = unitPoint - unitPoint2;
            MoveFixedBoundingRectangle(offset);
        }

        public void ResetOpacity()
        {
            if (_OldOpacity != -1.0)
            {
                _Opacity = _OldOpacity;
                _OldOpacity = -1.0;
                SetDirty(isDirty: true);
            }
        }

        public void UpdateOpacity(double opacity)
        {
            if (_OldOpacity == -1.0)
            {
                _OldOpacity = _Opacity;
            }
            _Opacity = opacity;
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
            double double_ = _FixedBoundingRectangle.X + offset.X;
            double double_2 = _FixedBoundingRectangle.Y + offset.Y;
            _FixedBoundingRectangle = new RectangleF(double_, double_2, _FixedBoundingRectangle.Width, _FixedBoundingRectangle.Height);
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
