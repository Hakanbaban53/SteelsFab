using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public class InputControlPopup : BasePopup
{
	[CompilerGenerated]
	private bool bool_0;

	protected bool CanFocus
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

	public InputControlPopup()
	{
		CanFocus = true;
	}

	public void EnableFocus()
	{
		CanFocus = true;
	}

	public void DisableFocus()
	{
		CanFocus = false;
	}
}
