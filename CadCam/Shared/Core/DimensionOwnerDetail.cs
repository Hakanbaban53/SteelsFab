using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.Core
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class DimensionOwnerDetail(IDrawObject? idrawObject0, List<UnitPoint> list0)
    {
        [ProtoMember(1)]
        public List<UnitPoint> Points = list0;

        [ProtoMember(2, AsReference = true)]
        public IDrawObject? OwnerObject = idrawObject0;

        public DimensionOwnerDetail Clone()
        {
            List<UnitPoint> list = [.. Points];
            return new DimensionOwnerDetail(OwnerObject, list);
        }

        public DimensionOwnerDetail Clone(bool bool0)
        {
            if (!bool0)
            {
                return Clone();
            }
            List<UnitPoint> list = [.. Points];
            return new DimensionOwnerDetail(OwnerObject?.Clone(), list);
        }
    }
}
