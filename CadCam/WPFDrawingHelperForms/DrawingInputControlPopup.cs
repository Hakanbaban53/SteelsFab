using System.Windows.Input;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public class DrawingInputControlPopup : InputControlPopup
{
	protected override void OnLostKeyboardFocus(KeyboardFocusChangedEventArgs e)
	{
		base.OnLostKeyboardFocus(e);
		FocusControl();
	}

	public void FocusControl()
	{
		if (this.IsEligible() && !IsKeyboardFocusWithin && CanFocus)
		{
			Child.Focus();
		}
	}
}
