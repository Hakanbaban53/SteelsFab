using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.Shared.Core;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Toolpaths
{
    [ProtoContract(SkipConstructor = true)]
    internal class CutEdgeNotCutEdgeInfo(bool isAutomatic, CommonEnums.CutEdgeNotCutEdgeMode cutEdgeNotCutEdgeMode)
    {
        [ProtoMember(1)]
        [LegacyName("_IsAppliedAutomatically")]
        public bool IsAppliedAutomatically { get; private set; } = isAutomatic;

        [ProtoMember(2)]
        [LegacyName("_Mode")]
        public CommonEnums.CutEdgeNotCutEdgeMode Mode { get; private set; } = cutEdgeNotCutEdgeMode;

        public void SetInfo(CommonEnums.CutEdgeNotCutEdgeMode cutEdgeNotCutEdgeMode)
        {
            Mode = cutEdgeNotCutEdgeMode;
        }

        public void SetInfo(bool isAppliedAutomatically, CommonEnums.CutEdgeNotCutEdgeMode cutEdgeNotCutEdgeMode)
        {
            IsAppliedAutomatically = isAppliedAutomatically;
            Mode = cutEdgeNotCutEdgeMode;
        }

        public CutEdgeNotCutEdgeInfo Clone()
        {
            return new CutEdgeNotCutEdgeInfo(IsAppliedAutomatically, Mode);
        }
    }
}
