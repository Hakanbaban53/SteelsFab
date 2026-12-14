using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Directx2D;

public abstract class IBusyIndicatorManager<T> where T : class
{
	[CompilerGenerated]
	private T gparam_0;

	protected T BusyIndicator
	{
		[CompilerGenerated]
		get
		{
			return gparam_0;
		}
		[CompilerGenerated]
		set
		{
			gparam_0 = value;
		}
	}
}
