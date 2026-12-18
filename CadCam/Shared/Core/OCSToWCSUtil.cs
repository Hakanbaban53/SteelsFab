using netDxf;

namespace SteelsCAM.CadCam;

public class OCSToWCSUtil
{
	public static UnitPoint ConvertOCSToWCS(UnitPoint unitPoint_0, double double_0, double double_1, double double_2)
	{
		Vector3 vector3_ = new Vector3(unitPoint_0.XWhole, unitPoint_0.YWhole, 0.0);
		Vector3 vector3_2 = new Vector3(double_0, double_1, double_2);
		Vector3 vector = MathHelper.Transform(vector3_, vector3_2, CoordinateSystem.Object, CoordinateSystem.World);
		return new UnitPoint(vector.X, vector.Y);
	}

	public static UnitPoint ConvertOCSToWCS(UnitPoint unitPoint_0, double double_0, double double_1, double double_2, double double_3)
	{
		Vector3 vector3_ = new Vector3(unitPoint_0.XWhole, unitPoint_0.YWhole, double_0);
		Vector3 vector3_2 = new Vector3(double_1, double_2, double_3);
		Vector3 vector = MathHelper.Transform(vector3_, vector3_2, CoordinateSystem.Object, CoordinateSystem.World);
		return new UnitPoint(vector.X, vector.Y);
	}
}
