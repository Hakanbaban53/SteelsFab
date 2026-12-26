using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.Shared.Core;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Toolpaths
{
    [ProtoContract(SkipConstructor = true)]
    internal class CutEdgeNotCutEdgeInfo(bool isAutomatic, CommonEnums.CutEdgeNotCutEdgeMode cutEdgeNotCutEdgeMode0)
    {
        [ProtoMember(1)]
        [LegacyName("_IsAppliedAutomatically")]
        public bool IsAppliedAutomatically { get; private set; } = isAutomatic;

        [ProtoMember(2)]
        [LegacyName("_Mode")]
        public CommonEnums.CutEdgeNotCutEdgeMode Mode { get; private set; } = cutEdgeNotCutEdgeMode0;

        public void SetInfo(CommonEnums.CutEdgeNotCutEdgeMode cutEdgeNotCutEdgeMode0)
        {
            Mode = cutEdgeNotCutEdgeMode0;
        }

        public void SetInfo(bool isAppliedAutomatically, CommonEnums.CutEdgeNotCutEdgeMode cutEdgeNotCutEdgeMode0)
        {
            IsAppliedAutomatically = isAppliedAutomatically;
            Mode = cutEdgeNotCutEdgeMode0;
        }

        public CutEdgeNotCutEdgeInfo Clone()
        {
            return new CutEdgeNotCutEdgeInfo(IsAppliedAutomatically, Mode);
        }
    }
}
