using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class DimensionOwnerDetail
    {
        [ProtoMember(1)]
        public List<UnitPoint> Points;

        [ProtoMember(2, AsReference = true)]
        public IDrawObject OwnerObject;

        public DimensionOwnerDetail(IDrawObject idrawObject_0, List<UnitPoint> list_0)
        {
            OwnerObject = idrawObject_0;
            Points = list_0;
        }

        public DimensionOwnerDetail Clone()
        {
            List<UnitPoint> list = new();
            list.AddRange(Points);
            return new DimensionOwnerDetail(OwnerObject, list);
        }

        public DimensionOwnerDetail Clone(bool bool_0)
        {
            if (!bool_0)
            {
                return Clone();
            }
            List<UnitPoint> list = new();
            list.AddRange(Points);
            return new DimensionOwnerDetail(OwnerObject.Clone(), list);
        }
    }
}
