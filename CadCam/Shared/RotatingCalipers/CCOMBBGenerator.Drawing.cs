using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.Shared.RotatingCalipers
{
    internal partial class CCOMBBGenerator
    {
        public static OBBData? CreateOrientedBoundingBox(IReadOnlyList<IDrawObject> list0)
        {
            List<UnitPoint> list_1 = Smethod1(list0);
            return CreateOrientedBoundingBox(list_1);
        }

        private static List<UnitPoint> Smethod1(IReadOnlyList<IDrawObject> list_0)
        {
            List<UnitPoint> list = [];
            foreach (UnitPoint[] item in list_0.Select(idrawObject_0 => idrawObject_0.GetPolylinePoints(isAllPoints: false)))
            {
                if (list.Count > 0)
                {
                    list.AddRange(list.Last().IsEqual(item.First()) ? item.Skip(1) : item);
                }
                else
                {
                    list.AddRange(item);
                }
            }
            return list;
        }

    }
}
