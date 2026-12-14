using System;
using System.Runtime.CompilerServices;
using System.Windows;

namespace SteelsCAM.CadCam;

public class NewPipeSheetSize
{
	[CompilerGenerated]
	private double double_0;

	[CompilerGenerated]
	private double double_1;

	private double Height => Diameter * Math.PI;

	[LocCategory("")]
	[LocalizedDescription("ENTER_NEW_SHEET_SIZE")]
	[LocalizedDisplayName("Length")]
	public double Width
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

	[LocalizedDescription("ENTER_NEW_SHEET_SIZE")]
	[LocalizedDisplayName("Diameter")]
	[LocCategory("")]
	public double Diameter
	{
		[CompilerGenerated]
		get
		{
			return double_1;
		}
		[CompilerGenerated]
		set
		{
			double_1 = value;
		}
	}

	public Size GetSize()
	{
		return new Size(Width, Height);
	}
}
