using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Parts
{
    [Serializable]
    [ProtoContract]
    public class MirroredCommonCut : CommonCutType
    {
        [ProtoMember(1, AsReference = true)]
        public LineTool RefLine { get; set; }

        public override void Move(UnitPoint movementOffset)
        {
            RefLine.Move(movementOffset);
            base.Move(movementOffset);
        }

        public override void Rotate(UnitPoint refPoint, double angle)
        {
            RefLine.RotateShape(angle, refPoint);
            base.Rotate(refPoint, angle);
        }

        public override object Clone()
        {
            MirroredCommonCut mirroredCommonCut = new();
            mirroredCommonCut.ModifiedShape = ModifiedShape.Clone() as CAMShapeTool;
            mirroredCommonCut.OriginalShape = OriginalShape.Clone() as CAMShapeTool;
            mirroredCommonCut.RefLine = RefLine.Clone() as LineTool;
            return mirroredCommonCut;
        }
    }
}
