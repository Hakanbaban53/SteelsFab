using netDxf;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal static class OCSToWCSUtil
    {
        public static UnitPoint ConvertOCSToWCS(UnitPoint unitPoint0, double double0, double double1, double double2)
        {
            Vector3 vector3_ = new(unitPoint0.XWhole, unitPoint0.YWhole, 0.0);
            Vector3 vector3_2 = new(double0, double1, double2);
            Vector3 vector = MathHelper.Transform(vector3_, vector3_2, CoordinateSystem.Object, CoordinateSystem.World);
            return new UnitPoint(vector.X, vector.Y);
        }
    }
}
