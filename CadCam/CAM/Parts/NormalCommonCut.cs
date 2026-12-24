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
                ModifiedShape = (CAMShapeTool)RequireModifiedShape().Clone(),
                OriginalShape = (CAMShapeTool)RequireOriginalShape().Clone()
            };
            return normalCommonCut;
        }
    }
}
