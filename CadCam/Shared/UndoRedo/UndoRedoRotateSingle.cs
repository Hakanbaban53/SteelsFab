using System;
using System.Linq;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoRotateSingle : IUndoRedoBase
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

        public UndoRedoRotateSingle(string string0, double double0, UnitPoint unitPoint0, bool bool0)
        {
            _shapeId = string0;
            _degree = double0;
            _referencePoint = unitPoint0;
            _rotateLeadPoint = bool0;
        }

        public UndoRedoRotateSingle(string string0, double double0, UnitPoint unitPoint0, bool bool0, bool bool1 = false)
        {
            _shapeId = string0;
            _degree = double0;
            _referencePoint = unitPoint0;
            _rotateLeadPoint = bool0;
            _rotateDimension = bool1;
        }

        public bool DoUndo(ICanvas canvas)
        {
            double double_ = (360.0 - _degree) % 360.0;
            ArgumentNullException.ThrowIfNull(canvas);
            IDrawObject? drawObject = canvas.DataModel.DrawingObjects.FirstOrDefault(idrawObject_0 => (idrawObject_0 is not CAMShapeTool camShape) ? _shapeId.Contains(idrawObject_0.Id, StringComparison.Ordinal) : _shapeId.Contains(camShape.UniqueID, StringComparison.Ordinal));
            if (drawObject == null)
            {
                return false;
            }
            _ = RotationHelper.RotateShapeExtended(double_, _referencePoint, drawObject);
            if (canvas is CamCanvas wPFCamCanvas)
            {
                if (_rotateLeadPoint)
                {
                    if (drawObject is CAMShapeTool camshapeTool)
                    {
                        _ = wPFCamCanvas.ToolPath.RotateLeadPoint(camshapeTool, double_, _referencePoint);
                    }
                }
                if (_rotateDimension)
                {
                    Method0(wPFCamCanvas, drawObject, double_);
                }
            }
            drawObject.UpdateInRTreeDirect();
            return true;
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            IDrawObject? drawObject = canvas.DataModel.DrawingObjects.FirstOrDefault(idrawObject_0 => (idrawObject_0 is not CAMShapeTool camShape) ? _shapeId.Contains(idrawObject_0.Id, StringComparison.Ordinal) : _shapeId.Contains(camShape.UniqueID, StringComparison.Ordinal));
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
                    Method0(wPFCamCanvas, drawObject, _degree);
                }
            }
            drawObject.UpdateInRTreeDirect();
            return true;
        }

        private void Method0(CamCanvas wpfcamCanvas_0, IDrawObject idrawObject_0, double double_0)
        {
            DimensionUpdateHelper.RotationAngle = double_0;
            DimensionUpdateHelper.ReferencePoint = _referencePoint;
            DimensionUpdateHelper.UpdateDimensions(wpfcamCanvas_0, [idrawObject_0], CommonEnums.eCommandType.Rotate, bool3: false);
        }

    }
}
