using SteelsFab.CadCam.CAM.Lead;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    [ProtoContract]
    internal class UndoRedoLeadPoint
    {
        [ProtoMember(1, AsReference = true)]
        public LeadPoint? LeadPoint { get; set; }

        [ProtoMember(2)]
        public int LeadPointIndex { get; set; }
    }
}
