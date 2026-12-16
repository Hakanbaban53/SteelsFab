using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam;

[DefaultValue(0)]
[TypeConverter(typeof(RotationTypeConvertor))]
[Description("Expand to see the Rotation Degree")]
public class RotationWithReferancePoint
{
	[CompilerGenerated]
	private double double_0;

	[CompilerGenerated]
	private UnitPoint unitPoint_0;

	[DefaultValue(0)]
	[LocCategory("Rotation")]
	[LocalizedDisplayName("Degree")]
	[TypeConverter(typeof(DegreeConverter))]
	[LocalizedDescription("ENTER_ROTATION_ANGLE")]
	public double Degree
	{
		[CompilerGenerated]
		get
		{
			return double_0;
		}
		[CompilerGenerated]
		set
		{
			double_0 = value;
		}
	}

	[LocalizedDisplayName("ReferencePoint")]
	[Browsable(false)]
	[LocalizedDescription("Select_Referance_Point_To_Rotate")]
	public UnitPoint ReferancePoint
	{
		[CompilerGenerated]
		get
		{
			return unitPoint_0;
		}
		[CompilerGenerated]
		set
		{
			unitPoint_0 = value;
		}
	}

	[Browsable(false)]
	[LocalizedDisplayName("ReferencePoint", "-X")]
	[LocalizedDescription("Select_Referance_Point_To_Rotate")]
	public double ReferancePointX
	{
		get
		{
			return ReferancePoint.XWhole;
		}
		set
		{
			ReferancePoint = new UnitPoint(value, ReferancePoint.YWhole);
		}
	}

	[LocalizedDescription("Select_Referance_Point_To_Rotate")]
	[LocalizedDisplayName("ReferencePoint", "-Y")]
	[Browsable(false)]
	public double ReferancePointY
	{
		get
		{
			return ReferancePoint.YWhole;
		}
		set
		{
			ReferancePoint = new UnitPoint(ReferancePoint.XWhole, value);
		}
	}
}
