using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Bevel
{
    [Serializable]
    [ProtoContract]
    internal class BevelObjects
    {
        [ProtoMember(1, AsReference = true)]
        private IDrawObject? topBevel;

        public IDrawObject? TopBevelObject
        {
            get => topBevel; set => topBevel = value;
        }

        [ProtoMember(2, AsReference = true)]
        public List<IDrawObject> TopBevelAttachedObjects { get; set; } = [];

        [ProtoMember(3, AsReference = true)]
        public IDrawObject? BottomBevelObject { get; set; }

        [ProtoMember(4, AsReference = true)]
        public List<IDrawObject> BottomBevelAttachedObjects { get; set; } = [];
    }
}
