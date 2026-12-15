namespace SteelsCAM.CadCam.WPFCustomControlsLib.RulerControl;

public static class DipHelper
{
	private const double double_0 = 96.0;

	public static double MmToDip(double double_1)
	{
		return CmToDip(double_1 / 10.0);
	}

	public static double CmToDip(double double_1)
	{
		return double_1 * 96.0 / 2.54;
	}

	public static double InchToDip(double double_1)
	{
		return double_1 * 96.0;
	}

	public static double DipToInch(double double_1)
	{
		return double_1 / 96.0;
	}

	public static double PtToDip(double double_1)
	{
		return double_1 * 96.0 / 72.0;
	}

	public static double DipToCm(double double_1)
	{
		return double_1 * 2.54 / 96.0;
	}

	public static double DipToMm(double double_1)
	{
		return DipToCm(double_1) * 10.0;
	}

}
