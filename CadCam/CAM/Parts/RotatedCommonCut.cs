using System;
using SteelsCAM.CadCam.ShapeHelpers;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Parts
{
    [Serializable]
    [ProtoContract]
    public class RotatedCommonCut : CommonCutType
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
            RotatedCommonCut rotatedCommonCut = new();
            rotatedCommonCut.ModifiedShape = ModifiedShape.Clone() as CAMShapeTool;
            rotatedCommonCut.OriginalShape = OriginalShape.Clone() as CAMShapeTool;
            rotatedCommonCut.RefPoint = RefPoint;
            rotatedCommonCut.Angle = Angle;
            return rotatedCommonCut;
        }
    }
}
