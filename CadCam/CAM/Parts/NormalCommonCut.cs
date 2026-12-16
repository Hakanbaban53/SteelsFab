using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Parts;

[Serializable]
[ProtoContract]
public class NormalCommonCut : CommonCutType
{
#if FULL_CADCAM
	public override object Clone()
	{
		NormalCommonCut normalCommonCut = new NormalCommonCut();
		normalCommonCut.ModifiedShape = ModifiedShape.Clone() as CAMShapeTool;
		normalCommonCut.OriginalShape = OriginalShape.Clone() as CAMShapeTool;
		return normalCommonCut;
	}
#endif
}
