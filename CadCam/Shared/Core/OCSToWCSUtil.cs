using netDxf;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class OCSToWCSUtil
    {
        public static UnitPoint ConvertOCSToWCS(UnitPoint point, double normalX, double normalY, double normalZ)
        {
            Vector3 source = new(point.XWhole, point.YWhole, 0.0);
            Vector3 normal = new(normalX, normalY, normalZ);
            Vector3 vector = MathHelper.Transform(source, normal, CoordinateSystem.Object, CoordinateSystem.World);
            return new UnitPoint(vector.X, vector.Y);
        }
    }
}
