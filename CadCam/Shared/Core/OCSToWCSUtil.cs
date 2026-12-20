using netDxf;

namespace SteelsCAM.CadCam
{
    public class OCSToWCSUtil
    {
        public static UnitPoint ConvertOCSToWCS(UnitPoint unitPoint_0, double double_0, double double_1, double double_2)
        {
            Vector3 vector3_ = new(unitPoint_0.XWhole, unitPoint_0.YWhole, 0.0);
            Vector3 vector3_2 = new(double_0, double_1, double_2);
            Vector3 vector = MathHelper.Transform(vector3_, vector3_2, CoordinateSystem.Object, CoordinateSystem.World);
            return new UnitPoint(vector.X, vector.Y);
        }
    }
}
