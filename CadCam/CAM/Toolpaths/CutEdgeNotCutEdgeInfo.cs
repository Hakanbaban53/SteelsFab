using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAM.Toolpaths
{
    internal class CutEdgeNotCutEdgeInfo(bool isAutomatic, CommonEnums.CutEdgeNotCutEdgeMode cutEdgeNotCutEdgeMode)
    {
        public bool IsAppliedAutomatically { get; private set; } = isAutomatic;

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
