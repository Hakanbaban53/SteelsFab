using System;
using System.Collections.Generic;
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

        public UndoRedoRotateSingle(string string_0, double double_0, UnitPoint unitPoint_0, bool bool_0)
        {
            _shapeId = string_0;
            _degree = double_0;
            _referencePoint = unitPoint_0;
            _rotateLeadPoint = bool_0;
        }

        public UndoRedoRotateSingle(string string_0, double double_0, UnitPoint unitPoint_0, bool bool_0, bool bool_1 = false)
        {
            _shapeId = string_0;
            _degree = double_0;
            _referencePoint = unitPoint_0;
            _rotateLeadPoint = bool_0;
            _rotateDimension = bool_1;
        }

        public bool DoUndo(ICanvas canvas)
        {
            double double_ = (360.0 - _degree) % 360.0;
            IDrawObject drawObject = canvas.DataModel.DrawingObjects.Where((IDrawObject idrawObject_0) => (!(idrawObject_0 is CAMShapeTool)) ? _shapeId.Contains(idrawObject_0.Id) : _shapeId.Contains((idrawObject_0 as CAMShapeTool).UniqueID)).FirstOrDefault();
            if (drawObject == null)
            {
                return false;
            }
            RotationHelper.RotateShapeExtended(double_, _referencePoint, drawObject);
            if (canvas is CamCanvas)
            {
                CamCanvas wPFCamCanvas = canvas as CamCanvas;
                if (_rotateLeadPoint)
                {
                    CAMShapeTool camshapeTool_ = drawObject as CAMShapeTool;
                    wPFCamCanvas.ToolPath.RotateLeadPoint(camshapeTool_, double_, _referencePoint);
                }
                if (_rotateDimension)
                {
                    method_0(wPFCamCanvas, drawObject, double_);
                }
            }
            drawObject.UpdateInRTreeDirect();
            return true;
        }

        public bool DoRedo(ICanvas canvas)
        {
            IDrawObject drawObject = canvas.DataModel.DrawingObjects.Where((IDrawObject idrawObject_0) => (!(idrawObject_0 is CAMShapeTool)) ? _shapeId.Contains(idrawObject_0.Id) : _shapeId.Contains((idrawObject_0 as CAMShapeTool).UniqueID)).FirstOrDefault();
            if (drawObject == null)
            {
                return false;
            }
            RotationHelper.RotateShapeExtended(_degree, _referencePoint, drawObject);
            if (canvas is CamCanvas)
            {
                CamCanvas wPFCamCanvas = canvas as CamCanvas;
                if (_rotateLeadPoint)
                {
                    CAMShapeTool camshapeTool_ = drawObject as CAMShapeTool;
                    wPFCamCanvas.ToolPath.RotateLeadPoint(camshapeTool_, _degree, _referencePoint);
                }
                if (_rotateDimension)
                {
                    method_0(wPFCamCanvas, drawObject, _degree);
                }
            }
            drawObject.UpdateInRTreeDirect();
            return true;
        }

        private void method_0(CamCanvas wpfcamCanvas_0, IDrawObject idrawObject_0, double double_0)
        {
            DimensionUpdateHelper.RotationAngle = double_0;
            DimensionUpdateHelper.ReferencePoint = _referencePoint;
            DimensionUpdateHelper.UpdateDimensions(wpfcamCanvas_0, new List<IDrawObject> { idrawObject_0 }, CommonEnums.eCommandType.Rotate, bool_3: false);
        }

    }
}
