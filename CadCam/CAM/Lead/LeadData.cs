using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead
{
    [Serializable]
    [ProtoContract]
    public class LeadData
    {
        [ProtoMember(1)]
        public LeadPoint LeadPoint { get; set; }

        public IDrawObject OriginalDrawObject
        {
            get
            {
                if (LeadPoint != null)
                {
                    return LeadPoint.OriginalDrawObject;
                }
                return null;
            }
        }

        public BevelCuttingType Type => LeadPoint.Type;
    }
}
