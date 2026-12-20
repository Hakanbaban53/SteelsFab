using System;
using System.Linq;
using SteelsCAM.CadCam.ShapeHelpers;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoRotateImageSingle : IUndoRedoBase
    {
        [ProtoMember(1)]
        private readonly double _degree;

        [ProtoMember(2)]
        private readonly UnitPoint _referencePoint;

        [ProtoMember(3)]
        private readonly string _shapeId;

        public UndoRedoRotateImageSingle(string string_0, double double_0, UnitPoint unitPoint_0)
        {
            _shapeId = string_0;
            _degree = double_0;
            _referencePoint = unitPoint_0;
        }

        public bool DoUndo(ICanvas canvas)
        {
            double double_ = (360.0 - _degree) % 360.0;
            IDrawObject drawObject = canvas.DataModel.ImageLayer.Objects.FirstOrDefault((IDrawObject idrawObject_0) => idrawObject_0.Id == _shapeId);
            if (drawObject == null)
            {
                return false;
            }
            RotationHelper.RotateShapeExtended(double_, _referencePoint, drawObject);
            return true;
        }

        public bool DoRedo(ICanvas canvas)
        {
            IDrawObject drawObject = canvas.DataModel.ImageLayer.Objects.FirstOrDefault((IDrawObject idrawObject_0) => idrawObject_0.Id == _shapeId);
            if (drawObject == null)
            {
                return false;
            }
            RotationHelper.RotateShapeExtended(_degree, _referencePoint, drawObject);
            return true;
        }

    }
}
