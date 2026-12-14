using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace SteelsCAM.CadCam;

public class ToolPathGeometries
{
	[CompilerGenerated]
	private Geometry geometry_0;

	[CompilerGenerated]
	private Geometry geometry_1;

	[CompilerGenerated]
	private Geometry geometry_2;

	[CompilerGenerated]
	private Geometry geometry_3;

	[CompilerGenerated]
	private Geometry geometry_4;

	[CompilerGenerated]
	private Geometry geometry_5;

	public Geometry ToolPathGeometry
	{
		[CompilerGenerated]
		get
		{
			return geometry_0;
		}
		[CompilerGenerated]
		set
		{
			geometry_0 = value;
		}
	}

	public Geometry LeadInGeometry
	{
		[CompilerGenerated]
		get
		{
			return geometry_1;
		}
		[CompilerGenerated]
		set
		{
			geometry_1 = value;
		}
	}

	public Geometry LeadOutGeometry
	{
		[CompilerGenerated]
		get
		{
			return geometry_2;
		}
		[CompilerGenerated]
		set
		{
			geometry_2 = value;
		}
	}

	public Geometry PiercingHoleGeometry
	{
		[CompilerGenerated]
		get
		{
			return geometry_3;
		}
		[CompilerGenerated]
		set
		{
			geometry_3 = value;
		}
	}

	public Geometry BevelPiercingHoleGeometry
	{
		[CompilerGenerated]
		get
		{
			return geometry_4;
		}
		[CompilerGenerated]
		set
		{
			geometry_4 = value;
		}
	}

	public Geometry ZeroLeadInPiercingHoleGeometry
	{
		[CompilerGenerated]
		get
		{
			return geometry_5;
		}
		[CompilerGenerated]
		set
		{
			geometry_5 = value;
		}
	}

	public ToolPathGeometries()
	{
		ToolPathGeometry = new PathGeometry();
		LeadInGeometry = new PathGeometry();
		LeadOutGeometry = new PathGeometry();
		PiercingHoleGeometry = new PathGeometry();
		BevelPiercingHoleGeometry = new PathGeometry();
		ZeroLeadInPiercingHoleGeometry = new PathGeometry();
	}
}
