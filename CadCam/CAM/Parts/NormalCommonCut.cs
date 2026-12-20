using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Parts
{
    [Serializable]
    [ProtoContract]
    public class NormalCommonCut : CommonCutType
    {
        public override object Clone()
        {
            NormalCommonCut normalCommonCut = new()
            {
                ModifiedShape = ModifiedShape.Clone() as CAMShapeTool,
                OriginalShape = OriginalShape.Clone() as CAMShapeTool
            };
            return normalCommonCut;
        }
    }
}
