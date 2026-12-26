using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Linq;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoRotateImageSingle(string shapeId, double rotationDegrees, UnitPoint referencePoint) : IUndoRedoBase
    {
        [ProtoMember(1)]
        private readonly double _degree = rotationDegrees;

        [ProtoMember(2)]
        private readonly UnitPoint _referencePoint = referencePoint;

        [ProtoMember(3)]
        private readonly string _shapeId = shapeId;

        public bool DoUndo(ICanvas canvas)
        {
            double degree = (360.0 - _degree) % 360.0;
            ArgumentNullException.ThrowIfNull(canvas);
            IDrawObject? drawObject = canvas.DataModel.ImageLayer.Objects.FirstOrDefault(otherDrawObject => otherDrawObject.Id == _shapeId);
            if (drawObject == null)
            {
                return false;
            }
            _ = RotationHelper.RotateShapeExtended(degree, _referencePoint, drawObject);
            return true;
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            IDrawObject? drawObject = canvas.DataModel.ImageLayer.Objects.FirstOrDefault(otherDrawObject => otherDrawObject.Id == _shapeId);
            if (drawObject == null)
            {
                return false;
            }
            _ = RotationHelper.RotateShapeExtended(_degree, _referencePoint, drawObject);
            return true;
        }

    }
}
