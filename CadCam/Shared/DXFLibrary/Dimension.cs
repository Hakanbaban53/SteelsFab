using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using SteelsCAM.CadCam;
using SteelsCAM.DrawingGeometry;

namespace DXFLibrary;

public partial class Dimension : Entity
{
	private double double_0 = 1.0;

	[CompilerGenerated]
	private short short_0;

	[CompilerGenerated]
	private string string_3;

	[CompilerGenerated]
	private System.Drawing.PointF pointF_0;

	[CompilerGenerated]
	private System.Drawing.PointF pointF_1;

	[CompilerGenerated]
	private System.Drawing.PointF pointF_2;

	[CompilerGenerated]
	private System.Drawing.PointF pointF_3;

	[CompilerGenerated]
	private CommonEnums.DimensionType dimensionType_0;

	[CompilerGenerated]
	private string string_4;

	[CompilerGenerated]
	private bool bool_0;

	[CompilerGenerated]
	private double double_1;

	[CompilerGenerated]
	private double double_2;

	[CompilerGenerated]
	private System.Drawing.PointF pointF_4;

	[CompilerGenerated]
	private System.Drawing.PointF pointF_5;

	[CompilerGenerated]
	private System.Drawing.PointF pointF_6;

	[CompilerGenerated]
	private SteelsCAM.DrawingGeometry.PointF pointF_7;

	[CompilerGenerated]
	private SteelsCAM.DrawingGeometry.PointF pointF_8;

	[CompilerGenerated]
	private SteelsCAM.DrawingGeometry.PointF pointF_9;

	public short Color
	{
		[CompilerGenerated]
		get
		{
			return short_0;
		}
		[CompilerGenerated]
		set
		{
			short_0 = value;
		}
	}

	public string BlockName
	{
		[CompilerGenerated]
		get
		{
			return string_3;
		}
		[CompilerGenerated]
		set
		{
			string_3 = value;
		}
	}

	public System.Drawing.PointF DimensionReferencePoint1
	{
		[CompilerGenerated]
		get
		{
			return pointF_0;
		}
		[CompilerGenerated]
		set
		{
			pointF_0 = value;
		}
	}

	public System.Drawing.PointF DimensionReferencePoint2
	{
		[CompilerGenerated]
		get
		{
			return pointF_1;
		}
		[CompilerGenerated]
		set
		{
			pointF_1 = value;
		}
	}

	public System.Drawing.PointF DimensionLocationPoint
	{
		[CompilerGenerated]
		get
		{
			return pointF_2;
		}
		[CompilerGenerated]
		set
		{
			pointF_2 = value;
		}
	}

	public System.Drawing.PointF DimensionTextMidPoint
	{
		[CompilerGenerated]
		get
		{
			return pointF_3;
		}
		[CompilerGenerated]
		set
		{
			pointF_3 = value;
		}
	}

	public CommonEnums.DimensionType DimensionType
	{
		[CompilerGenerated]
		get
		{
			return dimensionType_0;
		}
		[CompilerGenerated]
		set
		{
			dimensionType_0 = value;
		}
	}

	public string DimensionText
	{
		[CompilerGenerated]
		get
		{
			return string_4;
		}
		[CompilerGenerated]
		set
		{
			string_4 = value;
		}
	}

	public bool SuppressText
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

	public double ExtrusionX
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

	public double ExtrusionY
	{
		[CompilerGenerated]
		get
		{
			return double_2;
		}
		[CompilerGenerated]
		set
		{
			double_2 = value;
		}
	}

	public double ExtrusionZ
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

	public System.Drawing.PointF Step1Point
	{
		[CompilerGenerated]
		get
		{
			return pointF_4;
		}
		[CompilerGenerated]
		set
		{
			pointF_4 = value;
		}
	}

	public System.Drawing.PointF Step2Point
	{
		[CompilerGenerated]
		get
		{
			return pointF_5;
		}
		[CompilerGenerated]
		set
		{
			pointF_5 = value;
		}
	}

	public System.Drawing.PointF Step3Point
	{
		[CompilerGenerated]
		get
		{
			return pointF_6;
		}
		[CompilerGenerated]
		set
		{
			pointF_6 = value;
		}
	}

	public SteelsCAM.DrawingGeometry.PointF ArcDefinitionPoint
	{
		[CompilerGenerated]
		get
		{
			return pointF_7;
		}
		[CompilerGenerated]
		set
		{
			pointF_7 = value;
		}
	}

	public SteelsCAM.DrawingGeometry.PointF CircumferencePoint
	{
		[CompilerGenerated]
		get
		{
			return pointF_8;
		}
		[CompilerGenerated]
		set
		{
			pointF_8 = value;
		}
	}

	public SteelsCAM.DrawingGeometry.PointF OppositeCircumferencePoint
	{
		[CompilerGenerated]
		get
		{
			return pointF_9;
		}
		[CompilerGenerated]
		set
		{
			pointF_9 = value;
		}
	}

	public Dimension(string string_5, string string_6, System.Drawing.PointF pointF_10, System.Drawing.PointF pointF_11, System.Drawing.PointF pointF_12, System.Drawing.PointF pointF_13, CommonEnums.DimensionType dimensionType_1, short short_1, string string_7, bool bool_1)
		: base(CommonEnums.eDXFSections.DIMENSION.ToString(), string_5)
	{
		dataAcceptanceList.AddRange(new int[22]
		{
			39, 10, 20, 30, 11, 21, 31, 13, 23, 33,
			14, 24, 34, 15, 25, 16, 26, 50, 3, 1,
			2, 70
		});
		method_6(0, new Data(5, "0"));
		AddReplace(8, "Dimensions");
		AddReplace(2, string_6);
		AddReplace(10, pointF_12.X);
		AddReplace(20, pointF_12.Y);
		AddReplace(11, pointF_13.X);
		AddReplace(21, pointF_13.Y);
		AddReplace(13, pointF_10.X);
		AddReplace(23, pointF_10.Y);
		AddReplace(14, pointF_11.X);
		AddReplace(24, pointF_11.Y);
		switch (dimensionType_1)
		{
		case CommonEnums.DimensionType.Vertical:
			AddReplace(50, 90.0);
			AddReplace(70, (short)0);
			break;
		case CommonEnums.DimensionType.Horizontal:
			AddReplace(70, (short)0);
			break;
		case CommonEnums.DimensionType.Angular:
			AddReplace(70, (short)2);
			break;
		case CommonEnums.DimensionType.Diameter:
			AddReplace(70, (short)3);
			break;
		case CommonEnums.DimensionType.Radius:
			AddReplace(70, (short)4);
			break;
		case CommonEnums.DimensionType.Diagonal:
		case CommonEnums.DimensionType.Align:
			AddReplace(70, (short)1);
			break;
		}
		AddReplace(62, short_1);
		AddReplace(1, bool_1 ? string.Empty : string_7);
	}

	public Dimension(string string_5, System.Drawing.PointF pointF_10, System.Drawing.PointF pointF_11, System.Drawing.PointF pointF_12, System.Drawing.PointF pointF_13, System.Drawing.PointF pointF_14, System.Drawing.PointF pointF_15, System.Drawing.PointF pointF_16, CommonEnums.DimensionType dimensionType_1, short short_1, string string_6, bool bool_1)
	{
		BlockName = string_5;
		DimensionReferencePoint1 = pointF_10;
		DimensionReferencePoint2 = pointF_11;
		DimensionLocationPoint = pointF_12;
		DimensionTextMidPoint = pointF_13;
		DimensionType = dimensionType_1;
		Color = short_1;
		DimensionText = string_6;
		SuppressText = bool_1;
		Step1Point = pointF_14;
		Step2Point = pointF_15;
		Step3Point = pointF_16;
	}

	public Dimension(string string_5, string string_6, System.Drawing.PointF pointF_10, System.Drawing.PointF pointF_11, System.Drawing.PointF pointF_12, CommonEnums.DimensionType dimensionType_1, short short_1)
		: base(CommonEnums.eDXFSections.DIMENSION.ToString(), string_5)
	{
		System.Drawing.PointF pointF = default;
		double num = 0.0;
		switch (dimensionType_1)
		{
		case CommonEnums.DimensionType.Vertical:
			num = 90.0;
			break;
		}
		dataAcceptanceList.AddRange(new int[17]
		{
			39, 10, 20, 30, 11, 21, 31, 13, 23, 33,
			14, 24, 34, 50, 3, 1, 2
		});
		method_6(0, new Data(5, "0"));
		method_6(1, new Data(100, "AcDbEntity"));
		AddReplace(8, "Dimensions");
		AddData(100, "AcDbDimension");
		AddReplace(2, string_6);
		AddReplace(10, pointF_12.X);
		AddReplace(20, pointF_12.Y);
		AddReplace(11, pointF.X);
		AddReplace(21, pointF.Y);
		AddData(100, "AcDbAlignedDimension");
		AddReplace(13, pointF_10.X);
		AddReplace(23, pointF_10.Y);
		AddReplace(14, pointF_11.X);
		AddReplace(24, pointF_11.Y);
		AddReplace(50, num);
		AddReplace(62, short_1);
	}


	public static Dimension DxfDimensionReadEx(Reader reader_0)
	{
		System.Drawing.PointF pointF_ = System.Drawing.PointF.Empty;
		System.Drawing.PointF pointF_2 = System.Drawing.PointF.Empty;
		System.Drawing.PointF pointF_3 = System.Drawing.PointF.Empty;
		System.Drawing.PointF pointF_4 = System.Drawing.PointF.Empty;
		string string_ = string.Empty;
		string string_2 = string.Empty;
		string string_3 = string.Empty;
		CommonEnums.DimensionType dimensionType_ = CommonEnums.DimensionType.Horizontal;
		short short_ = 0;
		while (true)
		{
			if (!Regex.IsMatch(reader_0.CurrentLineString, "^\\d*$") || !Enum.IsDefined(typeof(CommonEnums.eDXFCodes), Convert.ToInt32(reader_0.CurrentLineString)))
			{
				if (reader_0.IsExtendedData())
				{
					reader_0.IncreaseCurrentLineNumberBy2();
					continue;
				}
				if (reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.ENDSEC))
				{
					break;
				}
				reader_0.IncreaseCurrentLineNumberBy1();
				continue;
			}
			switch (reader_0.CurrentLineString)
			{
			case "100":
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_02c9;
			case "2":
				reader_0.IncreaseCurrentLineNumberBy1();
				string_2 = reader_0.CurrentLineString;
				goto IL_02c9;
			case "5":
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_02c9;
			case "8":
				reader_0.IncreaseCurrentLineNumberBy1();
				string_ = Convert.ToString(reader_0.CurrentLineString);
				goto IL_02c9;
			case "62":
				reader_0.IncreaseCurrentLineNumberBy1();
				short_ = Convert.ToInt16(reader_0.CurrentLineString);
				goto IL_02c9;
			case "70":
			{
				reader_0.IncreaseCurrentLineNumberBy1();
				short short_2 = 0;
				dimensionType_ = smethod_3(reader_0.CurrentLineString, ref short_2);
				goto IL_02c9;
			}
			case "1":
				if (!(reader_0.NextLineString == "0"))
				{
					reader_0.IncreaseCurrentLineNumberBy1();
					string_3 = reader_0.CurrentLineString;
				}
				goto IL_02c9;
			case "10":
				pointF_3 = reader_0.GetDimensionLinePoint();
				goto IL_02c9;
			case "11":
				pointF_4 = reader_0.GetDimensionTextMidPoint();
				goto IL_02c9;
			case "13":
				pointF_ = reader_0.GetDimensionStartXY();
				goto IL_02c9;
			case "14":
				pointF_2 = reader_0.GetDimensionEndXY();
				goto IL_02c9;
			case "50":
				reader_0.IncreaseCurrentLineNumberBy1();
				if (Convert.ToInt32(reader_0.CurrentLineString.ConvertToDoubleSafe()) != 0)
				{
					dimensionType_ = CommonEnums.DimensionType.Vertical;
				}
				goto IL_02c9;
			case "30":
			case "31":
			case "33":
			case "34":
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_02c9;
			default:
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_02c9;
			case "0":
				{
					return smethod_0(string_, string_2, pointF_, pointF_2, pointF_3, pointF_4, dimensionType_, short_, string_3);
				}
				IL_02c9:
				reader_0.ThrowExceptionIfEOFBeforeExpected();
				reader_0.IncreaseCurrentLineNumberBy1();
				break;
			}
		}
		return null;
	}

	public static Dimension DxfDimensionRead(Reader reader_0)
	{
		System.Drawing.PointF pointF_ = System.Drawing.PointF.Empty;
		System.Drawing.PointF pointF_2 = System.Drawing.PointF.Empty;
		System.Drawing.PointF pointF_3 = System.Drawing.PointF.Empty;
		System.Drawing.PointF pointF_4 = System.Drawing.PointF.Empty;
		System.Drawing.PointF empty = System.Drawing.PointF.Empty;
		System.Drawing.PointF empty2 = System.Drawing.PointF.Empty;
		System.Drawing.PointF empty3 = System.Drawing.PointF.Empty;
		string string_ = string.Empty;
		string string_2 = string.Empty;
		CommonEnums.DimensionType dimensionType_ = CommonEnums.DimensionType.Horizontal;
		short short_ = 0;
		while (true)
		{
			if (!Expressions.NumericRegex.IsMatch(reader_0.CurrentLineString) || !Enum.IsDefined(typeof(CommonEnums.eDXFCodes), Convert.ToInt32(reader_0.CurrentLineString)))
			{
				if (reader_0.IsExtendedData())
				{
					reader_0.IncreaseCurrentLineNumberBy2();
					continue;
				}
				if (reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.ENDSEC))
				{
					break;
				}
				reader_0.IncreaseCurrentLineNumberBy1();
				continue;
			}
			switch (reader_0.CurrentLineString)
			{
			case "100":
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_02f8;
			case "2":
				reader_0.IncreaseCurrentLineNumberBy1();
				string_ = reader_0.CurrentLineString;
				goto IL_02f8;
			case "5":
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_02f8;
			case "8":
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_02f8;
			case "62":
				reader_0.IncreaseCurrentLineNumberBy1();
				short_ = Convert.ToInt16(reader_0.CurrentLineString);
				goto IL_02f8;
			case "70":
			{
				reader_0.IncreaseCurrentLineNumberBy1();
				short short_2 = 0;
				dimensionType_ = smethod_3(reader_0.CurrentLineString, ref short_2);
				goto IL_02f8;
			}
			case "1":
				if (!(reader_0.NextLineString == "0"))
				{
					reader_0.IncreaseCurrentLineNumberBy1();
					string_2 = reader_0.CurrentLineString;
				}
				goto IL_02f8;
			case "10":
				pointF_3 = reader_0.GetDimensionLinePoint();
				goto IL_02f8;
			case "11":
				pointF_4 = reader_0.GetDimensionTextMidPoint();
				goto IL_02f8;
			case "13":
				pointF_ = reader_0.GetDimensionStartXY();
				goto IL_02f8;
			case "14":
				pointF_2 = reader_0.GetDimensionEndXY();
				goto IL_02f8;
			case "50":
				reader_0.IncreaseCurrentLineNumberBy1();
				if (Convert.ToInt32(reader_0.CurrentLineString.ConvertToDoubleSafe()) != 0)
				{
					dimensionType_ = CommonEnums.DimensionType.Vertical;
				}
				goto IL_02f8;
			case "999":
				reader_0.IncreaseCurrentLineNumberBy1();
				reader_0.GetPointsFromComment(reader_0.CurrentLineString, out empty, out empty2, out empty3);
				goto IL_02f8;
			case "30":
			case "31":
			case "33":
			case "34":
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_02f8;
			default:
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_02f8;
			case "0":
				{
					return smethod_1(string_, pointF_, pointF_2, pointF_3, pointF_4, empty, empty2, empty3, dimensionType_, short_, string_2);
				}
				IL_02f8:
				reader_0.ThrowExceptionIfEOFBeforeExpected();
				reader_0.IncreaseCurrentLineNumberBy1();
				break;
			}
		}
		return null;
	}

	private static Dimension smethod_0(string string_5, string string_6, System.Drawing.PointF pointF_10, System.Drawing.PointF pointF_11, System.Drawing.PointF pointF_12, System.Drawing.PointF pointF_13, CommonEnums.DimensionType dimensionType_1, short short_1, string string_7)
	{
		bool bool_ = false;
		if (string_7 == " ")
		{
			bool_ = true;
		}
		string_7 = string_7.Trim();
		if (string_7.ToLowerInvariant() == "null" || string_7 == "<>")
		{
			string_7 = smethod_2(pointF_10, pointF_11, dimensionType_1);
		}
		return new Dimension(string_5, string_6, pointF_10, pointF_11, pointF_12, pointF_13, dimensionType_1, short_1, string_7, bool_);
	}

	private static Dimension smethod_1(string string_5, System.Drawing.PointF pointF_10, System.Drawing.PointF pointF_11, System.Drawing.PointF pointF_12, System.Drawing.PointF pointF_13, System.Drawing.PointF pointF_14, System.Drawing.PointF pointF_15, System.Drawing.PointF pointF_16, CommonEnums.DimensionType dimensionType_1, short short_1, string string_6)
	{
		bool bool_ = false;
		if (string_6 == " ")
		{
			bool_ = true;
		}
		string_6 = string_6.Trim();
		if (string_6.ToLowerInvariant() == "null" || string_6 == "<>")
		{
			string_6 = smethod_2(pointF_10, pointF_11, dimensionType_1);
		}
		return new Dimension(string_5, pointF_10, pointF_11, pointF_12, pointF_13, pointF_14, pointF_15, pointF_16, dimensionType_1, short_1, string_6, bool_);
	}

	private static string smethod_2(System.Drawing.PointF pointF_10, System.Drawing.PointF pointF_11, CommonEnums.DimensionType dimensionType_1)
	{
		return Math.Abs((dimensionType_1 == CommonEnums.DimensionType.Horizontal) ? (pointF_10.X - pointF_11.X) : (pointF_10.Y - pointF_11.Y)).ToString();
	}

	private static CommonEnums.DimensionType smethod_3(string string_5, ref short short_1)
	{
		CommonEnums.DimensionType result = CommonEnums.DimensionType.Horizontal;
		if (short.TryParse(string_5, out short_1))
		{
			CommonEnums.AutocadDimensionTypeFlag autocadDimensionTypeFlag = (CommonEnums.AutocadDimensionTypeFlag)short_1;
			if ((autocadDimensionTypeFlag & CommonEnums.AutocadDimensionTypeFlag.BlockReference) == CommonEnums.AutocadDimensionTypeFlag.BlockReference)
			{
				autocadDimensionTypeFlag -= 32;
			}
			if ((autocadDimensionTypeFlag & CommonEnums.AutocadDimensionTypeFlag.OrdinteType) == CommonEnums.AutocadDimensionTypeFlag.OrdinteType)
			{
				autocadDimensionTypeFlag -= 64;
			}
			if ((autocadDimensionTypeFlag & CommonEnums.AutocadDimensionTypeFlag.UserTextPosition) == CommonEnums.AutocadDimensionTypeFlag.UserTextPosition)
			{
				autocadDimensionTypeFlag -= 128;
			}
			switch (autocadDimensionTypeFlag)
			{
			case CommonEnums.AutocadDimensionTypeFlag.Aligned:
				result = CommonEnums.DimensionType.Align;
				break;
			case CommonEnums.AutocadDimensionTypeFlag.Angular:
				result = CommonEnums.DimensionType.Angular;
				break;
			case CommonEnums.AutocadDimensionTypeFlag.Diameter:
				result = CommonEnums.DimensionType.Diameter;
				break;
			case CommonEnums.AutocadDimensionTypeFlag.Radius:
				result = CommonEnums.DimensionType.Radius;
				break;
			}
		}
		return result;
	}
}
