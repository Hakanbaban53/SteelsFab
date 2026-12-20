using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract]
    public class BevelObjects
    {
        [ProtoMember(1, AsReference = true)]
        private IDrawObject topBevel;

        public IDrawObject TopBevelObject
        {
            get
            {
                return topBevel;
            }
            set
            {
                topBevel = value;
            }
        }

        [ProtoMember(2, AsReference = true)]
        public List<IDrawObject> TopBevelAttachedObjects { get; set; }

        [ProtoMember(3, AsReference = true)]
        public IDrawObject BottomBevelObject { get; set; }

        [ProtoMember(4, AsReference = true)]
        public List<IDrawObject> BottomBevelAttachedObjects { get; set; }
    }
}
