using System.Collections.Generic;
using System.Linq;

namespace SteelsCAM.CadCam.RotatingCalipers
{
    public partial class CCOMBBGenerator
    {
        public static OBBData CreateOrientedBoundingBox(List<IDrawObject> list_0)
        {
            List<UnitPoint> list_1 = smethod_1(list_0);
            return CreateOrientedBoundingBox(list_1);
        }

        private static List<UnitPoint> smethod_1(List<IDrawObject> list_0)
        {
            List<UnitPoint> list = new();
            foreach (UnitPoint[] item in list_0.Select((IDrawObject idrawObject_0) => idrawObject_0.GetPolylinePoints(isAllPoints: false)))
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
