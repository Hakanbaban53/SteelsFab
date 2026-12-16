using System.Runtime.CompilerServices;
#if WINDOWS
using System.Windows;
#else
using Avalonia;
#endif

namespace SteelsCAM.CadCam;

public class SheetSize
{
	[CompilerGenerated]
	private double double_0;

	[CompilerGenerated]
	private double double_1;

	[LocCategory("Size")]
	[LocalizedDescription("ENTER_SHEET_SIZE")]
	[LocalizedDisplayName("Width")]
	public double Height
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

	[LocCategory("Size")]
	[LocalizedDisplayName("Length")]
	[LocalizedDescription("ENTER_SHEET_SIZE")]
	public double Width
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
