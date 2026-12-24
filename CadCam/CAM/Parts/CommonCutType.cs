using SteelsCAM.CadCam.Shared.Core;
using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Parts
{
    [Serializable]
    [ProtoContract]
    internal abstract class CommonCutType
        : ICloneable
    {
        [ProtoMember(1, AsReference = true)]
        public CAMShapeTool? ModifiedShape { get; set; }

        [ProtoMember(2, AsReference = true)]
        public CAMShapeTool? OriginalShape { get; set; }

        [ProtoMember(3, AsReference = true)]
        public CommonCutType? Parent { get; set; }

        internal CAMShapeTool RequireModifiedShape()
        {
            return ModifiedShape ?? throw new InvalidOperationException("The common cut has no placed shape.");
        }

        internal CAMShapeTool RequireOriginalShape()
        {
            return OriginalShape ?? throw new InvalidOperationException("The common cut has no original shape.");
        }

        public virtual void Move(UnitPoint movementOffset)
        {
            RequireModifiedShape().Move(movementOffset);
            RequireOriginalShape().Move(movementOffset);
            RequireModifiedShape().UpdateMeasurementsAndLocation();
            RequireOriginalShape().UpdateMeasurementsAndLocation();
        }

        public virtual void Rotate(UnitPoint refPoint, double angle)
        {
            RequireModifiedShape().RotateShape(angle, refPoint);
            RequireOriginalShape().RotateShape(angle, refPoint);
            RequireModifiedShape().UpdateMeasurementsAndLocation();
            RequireOriginalShape().UpdateMeasurementsAndLocation();
        }

        public abstract object Clone();
    }
}
