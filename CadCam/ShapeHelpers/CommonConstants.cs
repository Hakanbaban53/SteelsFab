using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace SteelsCAM.CadCam.ShapeHelpers;

public class CommonConstants
{
	public class NestedJobSubDirectories
	{
		public const string PDF = "PDF";

		public const string DXF = "DXF";

		public const string MPG = "MPG";
	}

	public class FileExtension
	{
		public const string DXF = ".DXF";

		public const string ESSI = ".MPG";

		public const string PDF = ".PDF";

		public const string GCODE = ".CAM";

		public const string CAM = ".CCM";

		public const string EXCEL = ".XLSX";

		public const string CCA = ".CCA";

		public const string NEST = ".NEST";

		public const string SSH = ".SSH";

		public const string PART = ".PART";

		public const string PIPE = ".PIPE";

		public const string NC = ".NC";

		public const string LXD = ".LXD";

		public static List<string> GetAllExtensions()
		{
			List<string> list = new List<string>();
			list.Add(".DXF");
			list.Add(".MPG");
			list.Add(".PDF");
			list.Add(".CAM");
			list.Add(".CCM");
			list.Add(".XLSX");
			list.Add(".CCA");
			list.Add(".NEST");
			list.Add(".jpg");
			list.Add(".gif");
			list.Add(".png");
			list.Add(".bmp");
			list.Add(".PIPE");
			list.Add(".NC");
			list.Add(".LXD");
			return list;
		}
	}

	public class DevelopementFlags
	{
		public const bool SupportMultipleLastCutEdge = true;
	}

	public class MachineTypes
	{
		public const string Plasma = "PLASMA";

		public const string Plasma400Amp = "PLASMA 400AMP";

		public const string Plasma460Amp = "PLASMA 460AMP";

		public const string Grating = "GRATING";

		public const string Oxygen = "OXYGEN";

		public const string FIB210 = "FIB210";

		public const string FIB3000 = "FIB3000";

		public static bool IsLaserMachine(string string_0)
		{
			if (string.IsNullOrEmpty(string_0))
			{
				return false;
			}
			switch (string_0.ToUpperInvariant())
			{
			case "FIB210":
			case "FIB3000":
				return true;
			default:
				return false;
			}
		}
	}

	public const string G21 = "G21";

	public const string G90 = "G90";

	public const string G41 = "G41";

	public const string M03 = "M03";

	public const string M05 = "M05";

	public const string M07 = "M07";

	public const string M08 = "M08";

	public const string M09 = "M09";

	public const string M10 = "M10";

	public const string G03 = "G03";

	public const string G00 = "G00";

	public const string G01 = "G01";

	public const string G02 = "G02";

	public const double ErrorToolLength = 5.0;

	public const double MMPerInch = 25.4;

	public const double InchPerMm = 0.03937;

	public const int SafeInchPrecision = 2;

	public const int SafeMmPrecision = 0;

	public const string UniqueIdPrefix = "UID";

	public const int PolygonSides = 6;

	public const double RightAngleRadians = Math.PI / 2.0;

	public const double ReverseRightAngleRadians = 4.71238898038469;

	public const double MinimumSweepAngle = 0.001;

	public const double MinimumArcLength = 0.01;

	public const char DegreeSymbol = '°';

	public const char DiameterSymbol = 'Ø';

	public const char RadiusSymbol = 'R';

	public const double RightAngleReverseRadian = 4.71238898038469;

	public const double RightAngleRadian = Math.PI / 2.0;

	private const double double_0 = 3000.0;

	private const double double_1 = 1500.0;

	private const double double_2 = 25000.0;

	public const double SinglePrecision = 0.1;

	public const double TwoPrecision = 0.01;

	public const double ThressPrecision = 0.001;

	public const double FourPrecision = 0.0001;

	public const double FivePrecision = 1E-05;

	public const double SixPrecision = 1E-06;

	public const double MM_IntersectionRemovalVerticalDistance = 0.03;

	public const double Inch_IntersectionRemovalVerticalDistance = 0.0394;

	public const double AutoCorrectCamTolerance = 0.001;

	public const long LARGEFILESIZE = 203776L;

	public const string AutocadDiameterSymbol = "%%c";

	public const string AutocadDegreeSymbol = "%%d";

	public const double BevelExtraOffsetDistance = 1.15;

	public const int MinInnerCloseShapeCount = 50;

	public const string MarkGroupId = "MarkGroupId";

	public const string MILDSTEEL = "MILDSTEEL";

	public const string STAINLESS = "STAINLESSSTEEL";

	public const string ALUMINUM = "ALUMINUM";

	public const string MaterialType30A = "30A";

	public const string MaterialType40A = "40A";

	public const string MaterialType80A = "80A";

	public const string MaterialType45AN2N2 = "45A N2N2";

	public const string MaterialType45AF5N2 = "45A F5N2";

	public const string MaterialType80AAIRAIR = "80A AIR AIR";

	public const string MaterialType80AF5N2 = "80A F5N2";

	public const string PIPETHEMECOLORCODE = "#FEF8DE";

	public const string SeparatorBorderBackgroundColor1 = "#FDF8E8";

	public const string SeparatorBorderBackgroundColor2 = "#EDBA12";

	public const string SeparatorBorderBrushColor1 = "#FDF8E8";

	public const string SeparatorBorderBrushColor2 = "#FFFFCC";

	public static bool IsRulerVisibleOnStartup = Configuration.GetConfiguration().IsRulerVisible;

	public static CommonEnums.eMeasurementUnit CurrentMeasurementUnit = CommonEnums.eMeasurementUnit.MM;

	public static double MMScan = 1.0;

	public static int DefaultCommonCutGroupId = CAMShapeTool.DefaultCommonCutGroupId;

	public static double InsideTestDistance = smethod_0();

	public static double InsideTestDistancePointFive = smethod_1();

	public static double MaximumSheetLength = GetMaximumSheetLength();

	public static double MaximumSheetHeight = GetMaximumSheetHeight();

	public static double DefaultSheetLength = ((Configuration.GetConfiguration().MeasurementUnit == CommonEnums.eMeasurementUnit.MM) ? 3000.0 : 118.11000000000001);

	public static double DefaultSheetHeight = ((Configuration.GetConfiguration().MeasurementUnit == CommonEnums.eMeasurementUnit.MM) ? 1500.0 : 59.05500000000001);

	public static double ArrangeTolerance = 0.5;

	public static double MeetTolerance = 0.1;

	public static double PointTolerance = 0.0;

	public static double ResolveTolerance = 0.0;

	public static double CheckCloseShapeTolerance = 0.5;

	public static double CamCorrectCountourTolerance = 0.1;

	public static double ConnectionTolerance = 0.0001;

	public static double EssiPrecision = 0.015 * MMScan;

	public static double EssiPrecisionMM = 0.01;

	public static double EssiPrecisionInch = 0.001;

	public static double ExtensionObjectHitwidth = 5.0;

	public static double DefaultLaserSimulationKerf = 3.0;

	public static double IntersectionTestTolerance = 0.01;

	public static float LineIntersectionTestTolerance = 0.1f;

	public static float LineIntersectionTolerance = 0.001f;

	public static float CloseShapeLineIntersectionTestTolerance = 0.01f;

	public static double DigitOneTolerance = 1.0;

	public static string GuideObject = "ReferenceObject";

	public static string ReferenceLineId = "RefLine1";

	public static double IntersectionRemovalVerticalDistance = ((Configuration.GetConfiguration().MeasurementUnit == CommonEnums.eMeasurementUnit.MM) ? 0.03 : 0.0394);

	public static readonly string CLIENTAPPNAME = "Steel's CAM Pipe";

	public static readonly double CLIENTAPPVERSION = 0.0;

	public static SolidColorBrush PipeThemeColor
	{
		get
		{
			try
			{
				Color color = (Color)ColorConverter.ConvertFromString("#FEF8DE");
				return new SolidColorBrush(color);
			}
			catch (Exception)
			{
				return new SolidColorBrush(Color.FromRgb(254, 248, 222));
			}
		}
	}

	public static LinearGradientBrush PipeThemeSeparatorBorderBackgrounGradian
	{
		get
		{
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush();
			Color color = (Color)ColorConverter.ConvertFromString("#EDBA12");
			new SolidColorBrush(color);
			linearGradientBrush.StartPoint = new Point(0.5, 0.0);
			linearGradientBrush.EndPoint = new Point(0.5, 1.0);
			GradientStop gradientStop = new GradientStop();
			gradientStop.Color = color;
			gradientStop.Offset = 1.0;
			GradientStop value = gradientStop;
			linearGradientBrush.GradientStops.Add(value);
			color = (Color)ColorConverter.ConvertFromString("#FDF8E8");
			new SolidColorBrush(color);
			GradientStop gradientStop2 = new GradientStop();
			gradientStop2.Color = color;
			gradientStop2.Offset = 0.0;
			GradientStop value2 = gradientStop2;
			linearGradientBrush.GradientStops.Add(value2);
			return linearGradientBrush;
		}
	}

	public static LinearGradientBrush PipeThemeSeparatorBorderBrushGradian
	{
		get
		{
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush();
			Color color = (Color)ColorConverter.ConvertFromString("#FDF8E8");
			new SolidColorBrush(color);
			linearGradientBrush.StartPoint = new Point(0.5, 0.0);
			linearGradientBrush.EndPoint = new Point(0.5, 1.0);
			GradientStop gradientStop = new GradientStop();
			gradientStop.Color = color;
			gradientStop.Offset = 0.0;
			GradientStop value = gradientStop;
			linearGradientBrush.GradientStops.Add(value);
			color = (Color)ColorConverter.ConvertFromString("#FFFFCC");
			new SolidColorBrush(color);
			GradientStop gradientStop2 = new GradientStop();
			gradientStop2.Color = color;
			gradientStop2.Offset = 1.0;
			GradientStop value2 = gradientStop2;
			linearGradientBrush.GradientStops.Add(value2);
			return linearGradientBrush;
		}
	}

	private static double smethod_0()
	{
		if (Configuration.GetConfiguration().MeasurementUnit != CommonEnums.eMeasurementUnit.MM)
		{
			return 0.03937;
		}
		return 0.1;
	}

	private static double smethod_1()
	{
		if (Configuration.GetConfiguration().MeasurementUnit != CommonEnums.eMeasurementUnit.MM)
		{
			return 0.019685;
		}
		return 0.5;
	}

	public static double GetMaximumSheetLength()
	{
		if (Configuration.GetConfiguration().MeasurementUnit != CommonEnums.eMeasurementUnit.MM)
		{
			return 984.25;
		}
		return 25000.0;
	}

	public static double GetMaximumSheetHeight()
	{
		if (Configuration.GetConfiguration().MeasurementUnit != CommonEnums.eMeasurementUnit.MM)
		{
			return 984.25;
		}
		return 25000.0;
	}

	public static void SetMMScan(CommonEnums.eMeasurementUnit eMeasurementUnit_0)
	{
		MMScan = ((eMeasurementUnit_0 == CommonEnums.eMeasurementUnit.MM) ? 1.0 : 0.03937);
	}

	public static void Initialize()
	{
		IsRulerVisibleOnStartup = Configuration.GetConfiguration().IsRulerVisible;
	}

	public static void Update(CommonEnums.eMeasurementUnit eMeasurementUnit_0)
	{
		if (eMeasurementUnit_0 == CommonEnums.eMeasurementUnit.INCH)
		{
			smethod_2();
		}
		else
		{
			smethod_3();
		}
	}

	private static void smethod_2()
	{
		CurrentMeasurementUnit = CommonEnums.eMeasurementUnit.INCH;
		MMScan = 0.03937;
		InsideTestDistance = 0.03937;
		MeetTolerance *= 0.03937;
		PointTolerance *= 0.03937;
		ResolveTolerance *= 0.03937;
		ArrangeTolerance *= 0.03937;
		CheckCloseShapeTolerance *= 0.03937;
		CamCorrectCountourTolerance *= 0.03937;
		EssiPrecision = EssiPrecisionInch;
		IntersectionTestTolerance *= 0.03937;
		LineIntersectionTestTolerance *= 0.03937f;
		LineIntersectionTolerance *= 0.03937f;
		CloseShapeLineIntersectionTestTolerance *= 0.03937f;
		DigitOneTolerance *= 0.03937;
	}

	private static void smethod_3()
	{
		CurrentMeasurementUnit = CommonEnums.eMeasurementUnit.MM;
		MMScan = 1.0;
		InsideTestDistance = 0.1;
		MeetTolerance = 0.1;
		PointTolerance = 0.0;
		ResolveTolerance = 0.0;
		ArrangeTolerance = 0.5;
		CheckCloseShapeTolerance = 0.5;
		CamCorrectCountourTolerance = 0.1;
		EssiPrecision = EssiPrecisionMM;
		IntersectionTestTolerance = 0.01;
		LineIntersectionTestTolerance = 0.1f;
		LineIntersectionTolerance = 0.001f;
		CloseShapeLineIntersectionTestTolerance = 0.01f;
		DigitOneTolerance = 1.0;
	}
}
