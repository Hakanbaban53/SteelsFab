using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.Shared.RotatingCalipers
{
    internal partial class CCOMBBGenerator
    {
        public static OBBData? CreateOrientedBoundingBox(IReadOnlyList<IDrawObject> drawObjects)
        {
            List<UnitPoint> unitPoints = CollectPolylinePoints(drawObjects);
            return CreateOrientedBoundingBox(unitPoints);
        }

        private static List<UnitPoint> CollectPolylinePoints(IReadOnlyList<IDrawObject> drawObjects)
        {
            List<UnitPoint> list = [];
            foreach (UnitPoint[] item in drawObjects.Select(drawObject => drawObject.GetPolylinePoints(isAllPoints: false)))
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
