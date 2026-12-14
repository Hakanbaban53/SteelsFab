using System;
using System.Windows;
using System.Windows.Media;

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

	private static Point smethod_0()
	{
		PresentationSource presentationSource = PresentationSource.FromVisual(Application.Current.MainWindow);
		Matrix transformToDevice = presentationSource.CompositionTarget.TransformToDevice;
		return new Point(transformToDevice.M11, transformToDevice.M22);
	}

	public static Point GetSystemDpi()
	{
		Point point = smethod_0();
		return new Point(point.X * 96.0, point.Y * 96.0);
	}

	public static Point GetPhysicalDpi(double double_1)
	{
		Point point = smethod_0();
		double num = SystemParameters.PrimaryScreenWidth * point.X;
		double num2 = SystemParameters.PrimaryScreenHeight * point.Y;
		double num3 = num / num2;
		double num4 = double_1 / Math.Sqrt(num3 * num3 + 1.0);
		double num5 = num3 * num4;
		double x = Math.Round(num / num5);
		double y = Math.Round(num2 / num4);
		return new Point(x, y);
	}

	public static Point DpiToScaleFactor(Point point_0)
	{
		Point systemDpi = GetSystemDpi();
		return new Point(point_0.X / systemDpi.X, point_0.Y / systemDpi.Y);
	}

	public static Point GetScreenIndependentScaleFactor(double double_1)
	{
		return DpiToScaleFactor(GetPhysicalDpi(double_1));
	}
}
