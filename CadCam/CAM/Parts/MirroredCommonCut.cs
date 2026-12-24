using SteelsCAM.CadCam.Shared.Core;
using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Parts
{
    [Serializable]
    [ProtoContract]
    internal class MirroredCommonCut : CommonCutType
    {
        [ProtoMember(1, AsReference = true)]
        public LineTool? RefLine { get; set; }

        internal LineTool RequireRefLine()
        {
            return RefLine ?? throw new InvalidOperationException("The mirrored common cut has no mirror line.");
        }

        public override void Move(UnitPoint movementOffset)
        {
            RequireRefLine().Move(movementOffset);
            base.Move(movementOffset);
        }

        public override void Rotate(UnitPoint refPoint, double angle)
        {
            RequireRefLine().RotateShape(angle, refPoint);
            base.Rotate(refPoint, angle);
        }

        public override object Clone()
        {
            MirroredCommonCut mirroredCommonCut = new()
            {
                ModifiedShape = (CAMShapeTool)RequireModifiedShape().Clone(),
                OriginalShape = (CAMShapeTool)RequireOriginalShape().Clone(),
                RefLine = (LineTool)RequireRefLine().Clone()
            };
            return mirroredCommonCut;
        }
    }
}
