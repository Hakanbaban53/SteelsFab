using System;
using System.Drawing;
using System.Windows.Forms;

namespace SteelsCAM.CadCam;

public class ScreenCaptureHelper
{
	public static WindowSnap Capture(IntPtr intptr_0)
	{
		try
		{
			return WindowSnap.GetWindowSnap(intptr_0, bool_5: true, Rectangle.Empty);
		}
		catch
		{
			MessageBox.Show(SteelsCAM.Localization.LocalizedText.Get("Diagnostics.InvalidWindowHandle"));
		}
		return null;
	}

	public static WindowSnap Capture(IntPtr intptr_0, Rectangle rectangle_0)
	{
		try
		{
			return WindowSnap.GetWindowSnap(intptr_0, bool_5: true, rectangle_0);
		}
		catch
		{
		}
		return null;
	}
}
