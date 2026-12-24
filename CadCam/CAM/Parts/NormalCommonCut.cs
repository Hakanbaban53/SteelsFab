using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Parts
{
    [Serializable]
    [ProtoContract]
    internal class NormalCommonCut : CommonCutType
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
