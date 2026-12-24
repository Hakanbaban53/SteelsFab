using System;
using SteelsCAM.CadCam.CAM.Lead;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.UndoRedo
{
    [Serializable]
    [ProtoContract]
    internal class UndoRedoLeadPoint
    {
        [ProtoMember(1, AsReference = true)]
        public LeadPoint? LeadPoint { get; set; }

        [ProtoMember(2)]
        public int LeadPointIndex { get; set; }
    }
}
