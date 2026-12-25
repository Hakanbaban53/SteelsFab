using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Lead
{
    [ProtoContract]
    internal class LeadData
    {
        [ProtoMember(1)]
        public LeadPoint? LeadPoint { get; set; }

        public IDrawObject? OriginalDrawObject => LeadPoint?.OriginalDrawObject;

        public BevelCuttingType Type => (LeadPoint ?? throw new UnreachableException("LeadPoint has no value.")).Type;
    }
}
