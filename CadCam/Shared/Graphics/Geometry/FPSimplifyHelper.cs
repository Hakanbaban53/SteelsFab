using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using nkast.Aether.Physics2D.Common;
using nkast.Aether.Physics2D.Common.PolygonManipulation;
using Vector2 = nkast.Aether.Physics2D.Common.Vector2;

namespace SteelsFab.CadCam.Shared.Graphics.Geometry
{
    internal static class FPSimplifyHelper
    {
        public static IEnumerable<UnitPoint> Simplify(List<UnitPoint> unitPoints, float simplifyTolerance)
        {
            System.ArgumentNullException.ThrowIfNull(unitPoints);
            Vertices vertices =
            [
                .. unitPoints.ConvertAll(unitPoint => new Vector2((float)unitPoint.XWhole, (float)unitPoint.YWhole)),
            ];
            Vertices otherVertices = SimplifyTools.DouglasPeuckerSimplify(vertices, simplifyTolerance);
            return otherVertices.ConvertAll(vector => new UnitPoint(vector.X, vector.Y));
        }
    }
}
