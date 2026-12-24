using SteelsCAM.CadCam.Shared.Core;
using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Toolpaths
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class CutEdgeNotCutEdgeInfo(bool bool0, CommonEnums.CutEdgeNotCutEdgeMode cutEdgeNotCutEdgeMode0)
    {
        [ProtoMember(1)]
        private bool _IsAppliedAutomatically { get; set; } = bool0;

        [ProtoMember(2)]
        private CommonEnums.CutEdgeNotCutEdgeMode _Mode { get; set; } = cutEdgeNotCutEdgeMode0;

        public bool IsAppliedAutomatically => _IsAppliedAutomatically;

        public CommonEnums.CutEdgeNotCutEdgeMode Mode => _Mode;

        public void SetInfo(CommonEnums.CutEdgeNotCutEdgeMode cutEdgeNotCutEdgeMode0)
        {
            _Mode = cutEdgeNotCutEdgeMode0;
        }

        public void SetInfo(bool bool0, CommonEnums.CutEdgeNotCutEdgeMode cutEdgeNotCutEdgeMode0)
        {
            _IsAppliedAutomatically = bool0;
            _Mode = cutEdgeNotCutEdgeMode0;
        }

        public CutEdgeNotCutEdgeInfo Clone()
        {
            return new CutEdgeNotCutEdgeInfo(IsAppliedAutomatically, Mode);
        }
    }
}
