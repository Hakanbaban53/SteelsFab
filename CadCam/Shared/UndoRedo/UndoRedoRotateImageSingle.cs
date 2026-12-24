using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using System.Linq;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoRotateImageSingle(string string0, double double0, UnitPoint unitPoint0) : IUndoRedoBase
    {
        [ProtoMember(1)]
        private readonly double _degree = double0;

        [ProtoMember(2)]
        private readonly UnitPoint _referencePoint = unitPoint0;

        [ProtoMember(3)]
        private readonly string _shapeId = string0;

        public bool DoUndo(ICanvas canvas)
        {
            double double_ = (360.0 - _degree) % 360.0;
            ArgumentNullException.ThrowIfNull(canvas);
            IDrawObject? drawObject = canvas.DataModel.ImageLayer.Objects.FirstOrDefault(idrawObject_0 => idrawObject_0.Id == _shapeId);
            if (drawObject == null)
            {
                return false;
            }
            _ = RotationHelper.RotateShapeExtended(double_, _referencePoint, drawObject);
            return true;
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            IDrawObject? drawObject = canvas.DataModel.ImageLayer.Objects.FirstOrDefault(idrawObject_0 => idrawObject_0.Id == _shapeId);
            if (drawObject == null)
            {
                return false;
            }
            _ = RotationHelper.RotateShapeExtended(_degree, _referencePoint, drawObject);
            return true;
        }

    }
}
