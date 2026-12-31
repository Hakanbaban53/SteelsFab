using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class DimensionOwnerDetail(IDrawObject? drawObject, List<UnitPoint> targetPoints)
    {
        public List<UnitPoint> Points = targetPoints;

        public IDrawObject? OwnerObject = drawObject;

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
