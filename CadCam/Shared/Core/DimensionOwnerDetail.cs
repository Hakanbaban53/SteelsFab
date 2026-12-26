using System.Collections.Generic;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.Core
{
    [ProtoContract(SkipConstructor = true)]
    internal class DimensionOwnerDetail(IDrawObject? idrawObject0, List<UnitPoint> targetPoints)
    {
        [ProtoMember(1)]
        public List<UnitPoint> Points = targetPoints;

        [ProtoMember(2, AsReference = true)]
        public IDrawObject? OwnerObject = idrawObject0;

        public DimensionOwnerDetail Clone()
        {
            List<UnitPoint> list = [.. Points];
            return new DimensionOwnerDetail(OwnerObject, list);
        }

        public DimensionOwnerDetail Clone(bool cloneOwner)
        {
            if (!cloneOwner)
            {
                return Clone();
            }
            List<UnitPoint> list = [.. Points];
            return new DimensionOwnerDetail(OwnerObject?.Clone(), list);
        }
    }
}
