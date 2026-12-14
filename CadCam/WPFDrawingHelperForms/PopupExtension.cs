namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public static class PopupExtension
{
	public static bool IsEligible(this BasePopup basePopup_0)
	{
		if (basePopup_0 != null && basePopup_0.Child != null && basePopup_0.IsInUse && basePopup_0.TargetApplicationMode == basePopup_0.CurrentApplicationMode)
		{
			return true;
		}
		return false;
	}
}
