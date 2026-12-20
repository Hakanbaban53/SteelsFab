using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Parts
{
    [Serializable]
    [ProtoContract]
    public abstract class CommonCutType
        : ICloneable
    {
        [ProtoMember(1, AsReference = true)]
        public CAMShapeTool ModifiedShape { get; set; }

        [ProtoMember(2, AsReference = true)]
        public CAMShapeTool OriginalShape { get; set; }

        [ProtoMember(3, AsReference = true)]
        public CommonCutType Parent { get; set; }

        public virtual void Move(UnitPoint movementOffset)
        {
            ModifiedShape.Move(movementOffset);
            OriginalShape.Move(movementOffset);
            ModifiedShape.UpdateMeasurementsAndLocation();
            OriginalShape.UpdateMeasurementsAndLocation();
        }

        public virtual void Rotate(UnitPoint refPoint, double angle)
        {
            ModifiedShape.RotateShape(angle, refPoint);
            OriginalShape.RotateShape(angle, refPoint);
            ModifiedShape.UpdateMeasurementsAndLocation();
            OriginalShape.UpdateMeasurementsAndLocation();
        }

        public abstract object Clone();
    }
}
