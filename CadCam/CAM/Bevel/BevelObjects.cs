using SteelsCAM.CadCam.Shared.ImportExport;
using SteelsCAM.CadCam.Shared.Core;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Bevel
{
    [ProtoContract]
    internal class BevelObjects
    {
        [field: ProtoMember(1, AsReference = true)]
        [LegacyName("topBevel")]
        public IDrawObject? TopBevelObject { get; set; }

        [ProtoMember(2, AsReference = true)]
        public List<IDrawObject> TopBevelAttachedObjects { get; set; } = [];

        [ProtoMember(3, AsReference = true)]
        public IDrawObject? BottomBevelObject { get; set; }

        [ProtoMember(4, AsReference = true)]
        public List<IDrawObject> BottomBevelAttachedObjects { get; set; } = [];
    }
}
