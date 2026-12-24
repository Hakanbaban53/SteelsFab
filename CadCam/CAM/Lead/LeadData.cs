using System;
using System.Diagnostics;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead
{
    [Serializable]
    [ProtoContract]
    public class LeadData
    {
        [ProtoMember(1)]
        public LeadPoint? LeadPoint { get; set; }

        public IDrawObject? OriginalDrawObject => LeadPoint?.OriginalDrawObject;

        public BevelCuttingType Type => (LeadPoint ?? throw new UnreachableException("LeadPoint has no value.")).Type;
    }
}
