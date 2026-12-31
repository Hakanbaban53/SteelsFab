using SteelsFab.CadCam.Shared.Core;
using System;

namespace SteelsFab.CadCam.CAM.Parts
{
    internal abstract class CommonCutType
        : ICloneable
    {
        public CAMShapeTool? ModifiedShape { get; set; }

        public CAMShapeTool? OriginalShape { get; set; }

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
