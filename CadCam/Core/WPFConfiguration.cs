using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using System.Windows.Media;

namespace SteelsCAM.CadCam;

public sealed class WPFConfiguration
{
	public const string ConfigurationFile = "AppConfigSetting.xml";

	private static WPFConfiguration wpfconfiguration_0;

	private static string string_0 = string.Empty;

	private Color color_0 = Colors.White;

	private Color color_1 = Colors.Black;

	private Color color_2 = Colors.Red;

	private Color color_3 = Colors.Green;

	private double double_0 = 6.0;

	private CommonEnums.eLeadInLeadOutType eLeadInLeadOutType_0;

	private CommonEnums.eLeadInLeadOutType eLeadInLeadOutType_1;

	private double double_1 = 3.0;

	private double double_2 = 45.0;

	private double double_3 = 3.0;

	private double double_4 = 45.0;

	private CommonEnums.eRotationDirection eRotationDirection_0 = CommonEnums.eRotationDirection.CW;

	private double double_5 = 3.0;

	private double double_6 = 45.0;

	private double double_7 = 3.0;

	private double double_8 = 45.0;

	private double double_9 = 5.0;

	private double double_10 = 5.0;

	private double double_11 = 5.0;

	private double double_12 = 5.0;

	private double double_13 = 3000.0;

	private double double_14 = 1500.0;

	private double double_15 = 5.0;

	private double double_16 = 2.0;

	private bool bool_0 = true;

	private int int_0;

	private int int_1;

	private int int_2;

	private CuttingTool cuttingTool_0;

	private CommonEnums.eLanguare eLanguare_0;

	private int int_3 = 4;

	private float float_0;

	private float float_1 = 90f;

	private float float_2 = 180f;

	private float float_3 = 270f;

	private double double_17 = 5.0;

	private double double_18 = 5.0;

	private double double_19 = 90.0;

	private double double_20 = 0.5;

	private double double_21 = 3.0;

	private double double_22 = 3.0;

	private double double_23 = 3.0;

	private double double_24 = 3.0;

	private double double_25 = 3.0;

	private double double_26 = 3.0;

	private double double_27 = 3.0;

	private double double_28 = 3.0;

	[CompilerGenerated]
	private bool bool_1;

	[CompilerGenerated]
	private bool bool_2;

	[CompilerGenerated]
	private bool bool_3;

	[CompilerGenerated]
	private bool bool_4;

	[CompilerGenerated]
	private List<NestingShape> list_0;

	[CompilerGenerated]
	private string string_1;

	[CompilerGenerated]
	private string string_2;

	[CompilerGenerated]
	private int int_4;

	[CompilerGenerated]
	private bool bool_5;

	[CompilerGenerated]
	private bool bool_6;

	[CompilerGenerated]
	private bool bool_7;

	[CompilerGenerated]
	private bool bool_8;

	[CompilerGenerated]
	private bool bool_9;

	[CompilerGenerated]
	private bool bool_10;

	[CompilerGenerated]
	private bool bool_11;

	[CompilerGenerated]
	private bool bool_12;

	[CompilerGenerated]
	private bool bool_13;

	[CompilerGenerated]
	private bool bool_14;

	public double OuterLeadInLength
	{
		get
		{
			return double_5;
		}
		set
		{
			double_5 = value;
		}
	}

	public double OuterLeadInAngle
	{
		get
		{
			return double_6;
		}
		set
		{
			double_6 = value;
		}
	}

	public double OuterLeadOutLength
	{
		get
		{
			return double_7;
		}
		set
		{
			double_7 = value;
		}
	}

	public double OuterLeadOutAngle
	{
		get
		{
			return double_8;
		}
		set
		{
			double_8 = value;
		}
	}

	public double InnerLeadInAngle
	{
		get
		{
			return double_2;
		}
		set
		{
			double_2 = value;
		}
	}

	public double InnerLeadInLength
	{
		get
		{
			return double_1;
		}
		set
		{
			double_1 = value;
		}
	}

	public double InnerLeadOutAngle
	{
		get
		{
			return double_4;
		}
		set
		{
			double_4 = value;
		}
	}

	public double InnerLeadOutLength
	{
		get
		{
			return double_3;
		}
		set
		{
			double_3 = value;
		}
	}

	public bool IsOuterLeadInAsArcSelected
	{
		[CompilerGenerated]
		get
		{
			return bool_1;
		}
		[CompilerGenerated]
		set
		{
			bool_1 = value;
		}
	}

	public bool IsOuterLeadOutAsArcSelected
	{
		[CompilerGenerated]
		get
		{
			return bool_2;
		}
		[CompilerGenerated]
		set
		{
			bool_2 = value;
		}
	}

	public bool IsInnerLeadInAsArcSelected
	{
		[CompilerGenerated]
		get
		{
			return bool_3;
		}
		[CompilerGenerated]
		set
		{
			bool_3 = value;
		}
	}

	public bool IsInnerLeadOutAsArcSelected
	{
		[CompilerGenerated]
		get
		{
			return bool_4;
		}
		[CompilerGenerated]
		set
		{
			bool_4 = value;
		}
	}

	public double OuterLeadInArcLength
	{
		get
		{
			if (double_21 != 0.0)
			{
				return double_21;
			}
			return 5.0;
		}
		set
		{
			double_21 = value;
		}
	}

	public double OuterLeadInArcRadius
	{
		get
		{
			if (double_22 != 0.0)
			{
				return double_22;
			}
			return 5.0;
		}
		set
		{
			double_22 = value;
		}
	}

	public double OuterLeadOutArcLength
	{
		get
		{
			return double_23;
		}
		set
		{
			double_23 = value;
		}
	}

	public double OuterLeadOutArcRadius
	{
		get
		{
			return double_24;
		}
		set
		{
			double_24 = value;
		}
	}

	public double InnerLeadInArcRadius
	{
		get
		{
			if (double_25 != 0.0)
			{
				return double_25;
			}
			return 5.0;
		}
		set
		{
			double_25 = value;
		}
	}

	public double InnerLeadInArcLength
	{
		get
		{
			if (double_26 != 0.0)
			{
				return double_26;
			}
			return 5.0;
		}
		set
		{
			double_26 = value;
		}
	}

	public double InnerLeadOutArcRadius
	{
		get
		{
			return double_27;
		}
		set
		{
			double_27 = value;
		}
	}

	public double InnerLeadOutArcLength
	{
		get
		{
			return double_28;
		}
		set
		{
			double_28 = value;
		}
	}

	public double LeadInArcRadius
	{
		get
		{
			return double_0;
		}
		set
		{
			double_0 = value;
		}
	}

	public Color BackgroundColor
	{
		get
		{
			return color_0;
		}
		set
		{
			color_0 = value;
		}
	}

	public Color DrawingColor
	{
		get
		{
			return color_1;
		}
		set
		{
			color_1 = value;
		}
	}

	public Color SelectedObjectColor
	{
		get
		{
			return color_2;
		}
		set
		{
			color_2 = value;
		}
	}

	public Color MarkingColor
	{
		get
		{
			return color_3;
		}
		set
		{
			color_3 = value;
		}
	}

	public double DistanceBetweenShapes
	{
		get
		{
			return double_15;
		}
		set
		{
			double_15 = value;
		}
	}

	public double SheetTopMargin
	{
		get
		{
			return double_9;
		}
		set
		{
			double_9 = value;
		}
	}

	public double SheetLeftMargin
	{
		get
		{
			return double_10;
		}
		set
		{
			double_10 = value;
		}
	}

	public double SheetBottomMargin
	{
		get
		{
			return double_11;
		}
		set
		{
			double_11 = value;
		}
	}

	public double SheetRightMargin
	{
		get
		{
			return double_12;
		}
		set
		{
			double_12 = value;
		}
	}

	public double SheetWidth
	{
		get
		{
			return double_13;
		}
		set
		{
			double_13 = value;
		}
	}

	public double SheetHeight
	{
		get
		{
			return double_14;
		}
		set
		{
			double_14 = value;
		}
	}

	public int MaterialId
	{
		get
		{
			return int_0;
		}
		set
		{
			int_0 = value;
		}
	}

	public int MaterialTypeId
	{
		get
		{
			return int_1;
		}
		set
		{
			int_1 = value;
		}
	}

	public int MaterialThicknessId
	{
		get
		{
			return int_2;
		}
		set
		{
			int_2 = value;
		}
	}

	public double CuttingOffset
	{
		get
		{
			return double_16;
		}
		set
		{
			double_16 = value;
		}
	}

	public bool UseOffsetFromDatabase
	{
		get
		{
			return bool_0;
		}
		set
		{
			bool_0 = value;
		}
	}

	public CuttingTool CuttingTool
	{
		get
		{
			return cuttingTool_0;
		}
		set
		{
			cuttingTool_0 = value;
		}
	}

	public CommonEnums.eLanguare CurrentLanguage
	{
		get
		{
			return eLanguare_0;
		}
		set
		{
			eLanguare_0 = value;
		}
	}

	public CommonEnums.eLeadInLeadOutType LeadInTypeEnum
	{
		get
		{
			return eLeadInLeadOutType_0;
		}
		set
		{
			eLeadInLeadOutType_0 = value;
		}
	}

	public CommonEnums.eLeadInLeadOutType LeadOutTypeEnum
	{
		get
		{
			return eLeadInLeadOutType_1;
		}
		set
		{
			eLeadInLeadOutType_1 = value;
		}
	}

	public CommonEnums.eRotationDirection DefaultDirectionEnum
	{
		get
		{
			return eRotationDirection_0;
		}
		set
		{
			eRotationDirection_0 = value;
		}
	}

	public int NoOfRotations
	{
		get
		{
			return int_3;
		}
		set
		{
			int_3 = value;
		}
	}

	public float FirstRotation
	{
		get
		{
			return float_0;
		}
		set
		{
			float_0 = value;
		}
	}

	public float SecondRotation
	{
		get
		{
			return float_1;
		}
		set
		{
			float_1 = value;
		}
	}

	public float ThirdRotation
	{
		get
		{
			return float_2;
		}
		set
		{
			float_2 = value;
		}
	}

	public float FourthRotation
	{
		get
		{
			return float_3;
		}
		set
		{
			float_3 = value;
		}
	}

	public double HorizontalScanDistance
	{
		get
		{
			return double_17;
		}
		set
		{
			double_17 = value;
		}
	}

	public double VerticalScanDistance
	{
		get
		{
			return double_18;
		}
		set
		{
			double_18 = value;
		}
	}

	public static string ConfigurationFileName
	{
		get
		{
			if (string.IsNullOrEmpty(string_0))
			{
				string_0 = Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "AppConfigSetting.xml");
			}
			return string_0;
		}
	}

	public List<NestingShape> LastNestingShapes
	{
		[CompilerGenerated]
		get
		{
			return list_0;
		}
		[CompilerGenerated]
		set
		{
			list_0 = value;
		}
	}

	public string ExportDirectoryPath
	{
		[CompilerGenerated]
		get
		{
			return string_1;
		}
		[CompilerGenerated]
		set
		{
			string_1 = value;
		}
	}

	public string OutputFilePrefix
	{
		[CompilerGenerated]
		get
		{
			return string_2;
		}
		[CompilerGenerated]
		set
		{
			string_2 = value;
		}
	}

	public int ShapesDisplayCount
	{
		[CompilerGenerated]
		get
		{
			return int_4;
		}
		[CompilerGenerated]
		set
		{
			int_4 = value;
		}
	}

	public double RotationAngle
	{
		get
		{
			return double_19;
		}
		set
		{
			double_19 = value;
		}
	}

	public bool RoundESSI
	{
		[CompilerGenerated]
		get
		{
			return bool_5;
		}
		[CompilerGenerated]
		set
		{
			bool_5 = value;
		}
	}

	public bool IsDrawSmooth
	{
		[CompilerGenerated]
		get
		{
			return bool_6;
		}
		[CompilerGenerated]
		set
		{
			bool_6 = value;
		}
	}

	public double ToleranceValue
	{
		get
		{
			if (double_20 != 0.0)
			{
				return double_20;
			}
			return 0.5;
		}
		set
		{
			double_20 = value;
		}
	}

	public bool Strategy1
	{
		[CompilerGenerated]
		get
		{
			return bool_7;
		}
		[CompilerGenerated]
		set
		{
			bool_7 = value;
		}
	}

	public bool Strategy2
	{
		[CompilerGenerated]
		get
		{
			return bool_8;
		}
		[CompilerGenerated]
		set
		{
			bool_8 = value;
		}
	}

	public bool Strategy3
	{
		[CompilerGenerated]
		get
		{
			return bool_9;
		}
		[CompilerGenerated]
		set
		{
			bool_9 = value;
		}
	}

	public bool Strategy4
	{
		[CompilerGenerated]
		get
		{
			return bool_10;
		}
		[CompilerGenerated]
		set
		{
			bool_10 = value;
		}
	}

	public bool XAxisLeft
	{
		[CompilerGenerated]
		get
		{
			return bool_11;
		}
		[CompilerGenerated]
		set
		{
			bool_11 = value;
		}
	}

	public bool XAxisRight
	{
		[CompilerGenerated]
		get
		{
			return bool_12;
		}
		[CompilerGenerated]
		set
		{
			bool_12 = value;
		}
	}

	[DefaultValue(true)]
	public bool YAxisTop
	{
		[CompilerGenerated]
		get
		{
			return bool_13;
		}
		[CompilerGenerated]
		set
		{
			bool_13 = value;
		}
	}

	public bool YAxisBottom
	{
		[CompilerGenerated]
		get
		{
			return bool_14;
		}
		[CompilerGenerated]
		set
		{
			bool_14 = value;
		}
	}

	private WPFConfiguration()
	{
		ShapesDisplayCount = 1;
		Strategy1 = true;
		XAxisLeft = true;
		YAxisTop = true;
		IsDrawSmooth = true;
	}

	public static WPFConfiguration GetConfiguration()
	{
		if (wpfconfiguration_0 != null)
		{
			return wpfconfiguration_0;
		}
		if (!File.Exists(ConfigurationFileName))
		{
			wpfconfiguration_0 = smethod_0();
			return wpfconfiguration_0;
		}
		wpfconfiguration_0 = smethod_1();
		return wpfconfiguration_0;
	}

	private static WPFConfiguration smethod_0()
	{
		WPFConfiguration wPFConfiguration = new WPFConfiguration();
		Save(wPFConfiguration);
		wPFConfiguration.CuttingTool = GetDefaultCuttingTool();
		return wPFConfiguration;
	}

	private static WPFConfiguration smethod_1()
	{
		try
		{
			WPFConfiguration wPFConfiguration = SerializationHelper.ProtoDeserialize<WPFConfiguration>(ConfigurationFileName);
			if (wPFConfiguration == null)
			{
				return smethod_0();
			}
			if (wPFConfiguration.CuttingTool == null)
			{
				wPFConfiguration.CuttingTool = GetDefaultCuttingTool();
			}
			wPFConfiguration.method_0();
			return wPFConfiguration;
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
		return smethod_0();
	}

	private void method_0()
	{
		if (!Strategy1 && !Strategy2 && !Strategy3 && !Strategy4)
		{
			Strategy1 = true;
		}
		if (!XAxisLeft && !XAxisRight)
		{
			XAxisLeft = true;
		}
		if (!YAxisTop && !YAxisBottom)
		{
			YAxisTop = true;
		}
	}

	public static void Save(WPFConfiguration wpfconfiguration_1)
	{
		wpfconfiguration_1.CuttingTool = GetDefaultCuttingTool();
		SerializationHelper.ProtoSerialize(wpfconfiguration_1, ConfigurationFileName);
		wpfconfiguration_0 = wpfconfiguration_1;
	}

	public static WPFConfiguration Load()
	{
		return GetConfiguration();
	}

	public static CuttingTool GetDefaultCuttingTool()
	{
		CloseShapeTool closedShape = CloseShapeTool.GetClosedShape(new CloseShapeParameter(PolyLineTool.GetPolyLine(new PolyLineParameter(new UnitPoint[5]
		{
			new UnitPoint(10.0, 40.0),
			new UnitPoint(30.0, 40.0),
			new UnitPoint(30.0, 20.0),
			new UnitPoint(20.0, 0.0),
			new UnitPoint(10.0, 20.0)
		}))));
		List<CloseShapeTool> list = new List<CloseShapeTool>();
		list.Add(closedShape);
		List<CloseShapeTool> list2 = list;
		CAMShapeTool camshapeTool_ = new CAMShapeTool(list2, new List<CloseShapeTool>(), new List<CloseShapeTool>());
		return new CuttingTool(camshapeTool_);
	}
}
