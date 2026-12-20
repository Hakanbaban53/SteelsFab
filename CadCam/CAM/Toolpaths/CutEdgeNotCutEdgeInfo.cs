using System;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class CutEdgeNotCutEdgeInfo
    {
        [ProtoMember(1)]
        private bool _IsAppliedAutomatically { get; set; }

        [ProtoMember(2)]
        private CommonEnums.CutEdgeNotCutEdgeMode _Mode { get; set; }

        public bool IsAppliedAutomatically => _IsAppliedAutomatically;

        public CommonEnums.CutEdgeNotCutEdgeMode Mode => _Mode;

        public CutEdgeNotCutEdgeInfo(bool bool_0, CommonEnums.CutEdgeNotCutEdgeMode cutEdgeNotCutEdgeMode_0)
        {
            _IsAppliedAutomatically = bool_0;
            _Mode = cutEdgeNotCutEdgeMode_0;
        }

        public void SetInfo(CommonEnums.CutEdgeNotCutEdgeMode cutEdgeNotCutEdgeMode_0)
        {
            _Mode = cutEdgeNotCutEdgeMode_0;
        }

        public void SetInfo(bool bool_0, CommonEnums.CutEdgeNotCutEdgeMode cutEdgeNotCutEdgeMode_0)
        {
            _IsAppliedAutomatically = bool_0;
            _Mode = cutEdgeNotCutEdgeMode_0;
        }

        public CutEdgeNotCutEdgeInfo Clone()
        {
            return new CutEdgeNotCutEdgeInfo(IsAppliedAutomatically, Mode);
        }
    }
}
