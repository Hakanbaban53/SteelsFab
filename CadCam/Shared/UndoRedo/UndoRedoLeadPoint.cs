using System;
using SteelsCAM.CadCam.CAM.Lead;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract]
    public class UndoRedoLeadPoint
    {
        [ProtoMember(1, AsReference = true)]
        public LeadPoint? LeadPoint { get; set; }

        [ProtoMember(2)]
        public int LeadPointIndex { get; set; }
    }
}
