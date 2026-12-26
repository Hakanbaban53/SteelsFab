using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Linq;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoRotateSingle : IUndoRedoBase
    {
        [ProtoMember(1)]
        private readonly double _degree;

        [ProtoMember(2)]
        private readonly UnitPoint _referencePoint;

        [ProtoMember(3)]
        private readonly string _shapeId;

        [ProtoMember(4)]
        private readonly bool _rotateLeadPoint;

        [ProtoMember(5)]
        private readonly bool _rotateDimension;

        public UndoRedoRotateSingle(string shapeId, double degree, UnitPoint referencePoint, bool rotateLeadPoint)
        {
            _shapeId = shapeId;
            _degree = degree;
            _referencePoint = referencePoint;
            _rotateLeadPoint = rotateLeadPoint;
        }

        public UndoRedoRotateSingle(string shapeId, double degree, UnitPoint referencePoint, bool rotateLeadPoint, bool rotateDimension = false)
        {
            _shapeId = shapeId;
            _degree = degree;
            _referencePoint = referencePoint;
            _rotateLeadPoint = rotateLeadPoint;
            _rotateDimension = rotateDimension;
        }

        public bool DoUndo(ICanvas canvas)
        {
            double degree = (360.0 - _degree) % 360.0;
            ArgumentNullException.ThrowIfNull(canvas);
            IDrawObject? drawObject = canvas.DataModel.DrawingObjects.FirstOrDefault(otherDrawObject => (otherDrawObject is not CAMShapeTool camShape) ? _shapeId.Contains(otherDrawObject.Id, StringComparison.Ordinal) : _shapeId.Contains(camShape.UniqueID, StringComparison.Ordinal));
            if (drawObject == null)
            {
                return false;
            }
            _ = RotationHelper.RotateShapeExtended(degree, _referencePoint, drawObject);
            if (canvas is CamCanvas wPFCamCanvas)
            {
                if (_rotateLeadPoint)
                {
                    if (drawObject is CAMShapeTool camshapeTool)
                    {
                        _ = wPFCamCanvas.ToolPath.RotateLeadPoint(camshapeTool, degree, _referencePoint);
                    }
                }
                if (_rotateDimension)
                {
                    SetDimensionRotation(degree);
                }
            }
            drawObject.UpdateInRTreeDirect();
            return true;
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            IDrawObject? drawObject = canvas.DataModel.DrawingObjects.FirstOrDefault(otherDrawObject => (otherDrawObject is not CAMShapeTool camShape) ? _shapeId.Contains(otherDrawObject.Id, StringComparison.Ordinal) : _shapeId.Contains(camShape.UniqueID, StringComparison.Ordinal));
            if (drawObject == null)
            {
                return false;
            }
            _ = RotationHelper.RotateShapeExtended(_degree, _referencePoint, drawObject);
            if (canvas is CamCanvas wPFCamCanvas)
            {
                if (_rotateLeadPoint)
                {
                    if (drawObject is CAMShapeTool camshapeTool)
                    {
                        _ = wPFCamCanvas.ToolPath.RotateLeadPoint(camshapeTool, _degree, _referencePoint);
                    }
                }
                if (_rotateDimension)
                {
                    SetDimensionRotation(_degree);
                }
            }
            drawObject.UpdateInRTreeDirect();
            return true;
        }

        private void SetDimensionRotation(double rotationAngle)
        {
            DimensionUpdateHelper.RotationAngle = rotationAngle;
            DimensionUpdateHelper.ReferencePoint = _referencePoint;
        }

    }
}
