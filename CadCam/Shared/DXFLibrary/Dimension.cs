using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using SteelsCAM.CadCam;

namespace DXFLibrary;

public partial class Dimension : Entity
{
	internal UnitPoint DefinitionPoint { get; private set; }
	internal UnitPoint FirstReferencePoint { get; private set; }
	internal UnitPoint SecondReferencePoint { get; private set; }
	internal bool CanScaleLinearDimension { get; private set; }
	internal string UserText { get; private set; }
	internal bool UsesAutomaticText => string.IsNullOrEmpty(UserText) || UserText.Trim() == "<>";
	internal double LabelHorizontalAlignment { get; set; }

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

	public static Dimension DxfDimensionRead(Reader reader)
	{
		string blockName = string.Empty;
		string text = string.Empty;
		short color = 0;
		short flags = 0;
		double rotation = 0;
		var coordinates = new double?[4, 3];
		System.Drawing.PointF step1 = default, step2 = default, step3 = default;
		while (!reader.IsStartElement())
		{
			reader.ThrowExceptionIfEOFBeforeExpected();
			string value = reader.NextLineString;
			if (int.TryParse(reader.CurrentLineString, NumberStyles.Integer, CultureInfo.InvariantCulture, out int group))
			{
				switch (group)
				{
				case 2:
					blockName = value.Trim();
					break;
				case 1:
					text = value;
					break;
				case 62:
					short.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out color);
					break;
				case 70:
					short.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out flags);
					break;
				case 50:
					rotation = ReadCoordinate(value);
					break;
				case 999:
					reader.GetPointsFromComment(value, out step1, out step2, out step3);
					break;
				case 10 or 11 or 13 or 14 or 20 or 21 or 23 or 24 or 30 or 31 or 33 or 34:
					int point = (group % 10) switch { 0 => 0, 1 => 1, 3 => 2, _ => 3 };
					coordinates[point, group / 10 - 1] = ReadCoordinate(value);
					break;
				}
			}
			reader.IncreaseCurrentLineNumberBy2();
		}

		rotation = netDxf.MathHelper.NormalizeAngle(rotation);
		int kind = flags & 7;
		var type = kind switch
		{
			1 => CommonEnums.DimensionType.Align,
			2 => CommonEnums.DimensionType.Angular,
			3 => CommonEnums.DimensionType.Diameter,
			4 => CommonEnums.DimensionType.Radius,
			_ => rotation is 0 or 180 ? CommonEnums.DimensionType.Horizontal : CommonEnums.DimensionType.Vertical
		};
		var definition = PointAt(0);
		var textMidpoint = PointAt(1);
		var first = PointAt(2);
		var second = PointAt(3);
		var dimension = smethod_1(blockName, LegacyPoint(first), LegacyPoint(second), LegacyPoint(definition), LegacyPoint(textMidpoint),
			step1, step2, step3, type, color, text);
		dimension.DefinitionPoint = definition;
		dimension.FirstReferencePoint = first;
		dimension.SecondReferencePoint = second;
		dimension.CanScaleLinearDimension = (kind == 1 || kind == 0 && rotation is 0 or 90 or 180 or 270) &&
			IsPlanar(0) && IsPlanar(2) && IsPlanar(3);
		dimension.UserText = text;
		return dimension;

		UnitPoint PointAt(int point) => new(coordinates[point, 0] ?? 0, coordinates[point, 1] ?? 0);
		bool IsPlanar(int point) =>
			double.IsFinite(coordinates[point, 0] ?? double.NaN) && double.IsFinite(coordinates[point, 1] ?? double.NaN) &&
			(coordinates[point, 2] ?? 0) == 0;
		static System.Drawing.PointF LegacyPoint(UnitPoint point) => new((float)point.XWhole, (float)point.YWhole);
		static double ReadCoordinate(string value) =>
			Reader.TryReadDouble(value, out double coordinate) && double.IsFinite(coordinate) ? coordinate : double.NaN;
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
