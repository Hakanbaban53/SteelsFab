using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Parts
{
    [Serializable]
    [ProtoContract]
    internal class RotatedCommonCut : CommonCutType
    {
        [ProtoMember(1)]
        public double Angle { get; set; }

        [ProtoMember(2)]
        public UnitPoint RefPoint { get; set; }

        public override void Move(UnitPoint movementOffset)
        {
            RefPoint += movementOffset;
            base.Move(movementOffset);
        }

        public override void Rotate(UnitPoint refPoint, double angle)
        {
            RefPoint = PointHelper.GetRotatedPoint(RefPoint, refPoint, angle);
            base.Rotate(refPoint, angle);
        }

        public override object Clone()
        {
            RotatedCommonCut rotatedCommonCut = new()
            {
                ModifiedShape = (CAMShapeTool)RequireModifiedShape().Clone(),
                OriginalShape = (CAMShapeTool)RequireOriginalShape().Clone(),
                RefPoint = RefPoint,
                Angle = Angle
            };
            return rotatedCommonCut;
        }
    }
}
