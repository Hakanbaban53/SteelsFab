using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Parts
{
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
