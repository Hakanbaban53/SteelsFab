using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam;

[Obsolete("Parent class Offset Command is Obseleted")]
public class Offset
{
	[CompilerGenerated]
	private double double_0;

	[CompilerGenerated]
	private bool bool_0;

	[LocalizedDescription("Specify_Offset_value")]
	[LocalizedDisplayName("Offset_By")]
	[DefaultValue(5.0)]
	[TypeConverter(typeof(OffsetValueConverter))]
	public double OffsetBy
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

	[LocalizedDescription("Is_Default_Value_Description")]
	[LocalizedDisplayName("Is_Default_Value")]
	public bool IsDefaultOffsetValue
	{
		[CompilerGenerated]
		get
		{
			return bool_0;
		}
		[CompilerGenerated]
		set
		{
			bool_0 = value;
		}
	}
}
