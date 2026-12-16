using System;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using SteelsCAM.CadCam;

namespace DXFLibrary;

public class Insert : Entity
{
	[CompilerGenerated]
	private string string_3;

	[CompilerGenerated]
	private double double_0;

	[CompilerGenerated]
	private double double_1;

	[CompilerGenerated]
	private double double_2;

	[CompilerGenerated]
	private double double_3;

	[CompilerGenerated]
	private double double_4;

	[CompilerGenerated]
	private double double_5;

	[CompilerGenerated]
	private double double_6;

	[CompilerGenerated]
	private double double_7;

	[CompilerGenerated]
	private double double_8;

	public string Block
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

	public double X
	{
		[CompilerGenerated]
		get
		{
			return double_0;
		}
		[CompilerGenerated]
		set
		{
			double_0 = value;
		}
	}

	public double Y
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

	public double ExtrusionX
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

	public double ExtrusionY
	{
		[CompilerGenerated]
		get
		{
			return double_3;
		}
		[CompilerGenerated]
		set
		{
			double_3 = value;
		}
	}

	public double ExtrusionZ
	{
		[CompilerGenerated]
		get
		{
			return double_4;
		}
		[CompilerGenerated]
		set
		{
			double_4 = value;
		}
	}

	public double XScale
	{
		[CompilerGenerated]
		get
		{
			return double_5;
		}
		[CompilerGenerated]
		set
		{
			double_5 = value;
		}
	}

	public double YScale
	{
		[CompilerGenerated]
		get
		{
			return double_6;
		}
		[CompilerGenerated]
		set
		{
			double_6 = value;
		}
	}

	public double ZScale
	{
		[CompilerGenerated]
		get
		{
			return double_7;
		}
		[CompilerGenerated]
		set
		{
			double_7 = value;
		}
	}

	public double RotationAngle
	{
		[CompilerGenerated]
		get
		{
			return double_8;
		}
		[CompilerGenerated]
		set
		{
			double_8 = value;
		}
	}

	public Insert(string string_4, double double_9, double double_10, string string_5, double double_11, double double_12, double double_13, double double_14, double double_15, double double_16, double double_17)
		: this(string_4, double_9, double_10, string_5)
	{
		method_5(new Data(210, double_11));
		method_5(new Data(220, double_12));
		method_5(new Data(230, double_13));
		method_5(new Data(41, double_14));
		method_5(new Data(42, double_15));
		method_5(new Data(43, double_16));
		method_5(new Data(50, double_17));
	}

	public Insert(string string_4, double double_9, double double_10, string string_5)
		: base(CommonEnums.eDXFSections.INSERT.ToString(), string_5)
	{
		dataAcceptanceList.AddRange(new int[16]
		{
			66, 2, 10, 20, 30, 41, 42, 43, 50, 70,
			71, 44, 45, 210, 220, 230
		});
		method_5(new Data(2, string_4));
		method_5(new Data(10, double_9));
		method_5(new Data(20, double_10));
	}

	public Insert(string string_4, double double_9, double double_10, double double_11, double double_12, double double_13, double double_14, double double_15, double double_16, double double_17)
	{
		data = null;
		elements = null;
		dataAcceptanceList = null;
		elementAcceptanceList = null;
		Block = string_4;
		X = double_9;
		Y = double_10;
		ExtrusionX = double_11;
		ExtrusionY = double_12;
		ExtrusionZ = double_13;
		XScale = double_14;
		YScale = double_15;
		ZScale = double_16;
		RotationAngle = double_17;
	}

	public static Insert DxfInsertReadEx(Reader reader_0)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		string string_ = string.Empty;
		string string_2 = string.Empty;
		double double_3 = 0.0;
		double double_4 = 0.0;
		double double_5 = 1.0;
		double double_6 = 1.0;
		double double_7 = 1.0;
		double double_8 = 1.0;
		double double_9 = 0.0;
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
			switch ((CommonEnums.eDXFCodes)Enum.Parse(typeof(CommonEnums.eDXFCodes), reader_0.CurrentLineString.ToString()))
			{
			case CommonEnums.eDXFCodes.Y_20:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_2 = Reader.ReadSingle(reader_0.CurrentLineString);
				goto default;
			case CommonEnums.eDXFCodes.NAME_2:
				reader_0.IncreaseCurrentLineNumberBy1();
				string_2 = reader_0.CurrentLineString;
				goto default;
			case CommonEnums.eDXFCodes.LAYER_8:
				reader_0.IncreaseCurrentLineNumberBy1();
				string_ = Convert.ToString(reader_0.CurrentLineString);
				goto default;
			case CommonEnums.eDXFCodes.X_10:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_ = Reader.ReadSingle(reader_0.CurrentLineString);
				goto default;
			case CommonEnums.eDXFCodes.START_PARAM:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_6 = Reader.ReadSingle(reader_0.CurrentLineString);
				goto default;
			case CommonEnums.eDXFCodes.END_PARAM:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_7 = Reader.ReadSingle(reader_0.CurrentLineString);
				goto default;
			case CommonEnums.eDXFCodes.CONSTANTWIDTH:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_8 = Reader.ReadSingle(reader_0.CurrentLineString);
				goto default;
			case CommonEnums.eDXFCodes.START_ANGLE_50:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_9 = Reader.ReadSingle(reader_0.CurrentLineString);
				goto default;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_X_210:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_3 = reader_0.CurrentLineString.ConvertToDoubleSafe();
				goto default;
			case CommonEnums.eDXFCodes.HANDLE_5:
			case CommonEnums.eDXFCodes.STYLE_6:
			case CommonEnums.eDXFCodes.Z_30:
			case CommonEnums.eDXFCodes.Z_31:
			case CommonEnums.eDXFCodes.RADIUS_40:
			case CommonEnums.eDXFCodes.LINE_TYPE_SCALE_48:
			case CommonEnums.eDXFCodes.COLOR_62:
			case CommonEnums.eDXFCodes.ABSENT_OR_ZERO_67:
			case CommonEnums.eDXFCodes.SUBCLASS_MARKER_100:
			case CommonEnums.eDXFCodes.OPTIONAL_370:
				reader_0.IncreaseCurrentLineNumberBy1();
				goto default;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Z_230:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_5 = reader_0.CurrentLineString.ConvertToDoubleSafe();
				goto default;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Y_220:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_4 = reader_0.CurrentLineString.ConvertToDoubleSafe();
				goto default;
			default:
				reader_0.ThrowExceptionIfEOFBeforeExpected();
				reader_0.IncreaseCurrentLineNumberBy1();
				break;
			case CommonEnums.eDXFCodes.START_ELEMENT_0:
				return new Insert(string_2, double_, double_2, string_, double_3, double_4, double_5, double_6, double_7, double_8, double_9);
			}
		}
		throw new Exception(reader_0.CurrentLineString + " is not implemented for Insert...");
	}

	public static Insert DxfInsertRead(Reader reader_0)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		string string_ = string.Empty;
		double double_3 = 0.0;
		double double_4 = 0.0;
		double double_5 = 1.0;
		double double_6 = 1.0;
		double double_7 = 1.0;
		double double_8 = 1.0;
		double double_9 = 0.0;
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
			switch ((CommonEnums.eDXFCodes)Enum.Parse(typeof(CommonEnums.eDXFCodes), reader_0.CurrentLineString.ToString()))
			{
			case CommonEnums.eDXFCodes.Y_20:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_2 = Reader.ReadSingle(reader_0.CurrentLineString);
				goto default;
			case CommonEnums.eDXFCodes.NAME_2:
				reader_0.IncreaseCurrentLineNumberBy1();
				string_ = reader_0.CurrentLineString;
				goto default;
			case CommonEnums.eDXFCodes.LAYER_8:
				reader_0.IncreaseCurrentLineNumberBy1();
				goto default;
			case CommonEnums.eDXFCodes.X_10:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_ = Reader.ReadSingle(reader_0.CurrentLineString);
				goto default;
			case CommonEnums.eDXFCodes.START_PARAM:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_6 = Reader.ReadSingle(reader_0.CurrentLineString);
				goto default;
			case CommonEnums.eDXFCodes.END_PARAM:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_7 = Reader.ReadSingle(reader_0.CurrentLineString);
				goto default;
			case CommonEnums.eDXFCodes.CONSTANTWIDTH:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_8 = Reader.ReadSingle(reader_0.CurrentLineString);
				goto default;
			case CommonEnums.eDXFCodes.START_ANGLE_50:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_9 = Reader.ReadSingle(reader_0.CurrentLineString);
				goto default;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_X_210:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_3 = reader_0.CurrentLineString.ConvertToDoubleSafe();
				goto default;
			case CommonEnums.eDXFCodes.HANDLE_5:
			case CommonEnums.eDXFCodes.STYLE_6:
			case CommonEnums.eDXFCodes.Z_30:
			case CommonEnums.eDXFCodes.Z_31:
			case CommonEnums.eDXFCodes.RADIUS_40:
			case CommonEnums.eDXFCodes.LINE_TYPE_SCALE_48:
			case CommonEnums.eDXFCodes.COLOR_62:
			case CommonEnums.eDXFCodes.ABSENT_OR_ZERO_67:
			case CommonEnums.eDXFCodes.SUBCLASS_MARKER_100:
			case CommonEnums.eDXFCodes.OPTIONAL_370:
				reader_0.IncreaseCurrentLineNumberBy1();
				goto default;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Z_230:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_5 = reader_0.CurrentLineString.ConvertToDoubleSafe();
				goto default;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Y_220:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_4 = reader_0.CurrentLineString.ConvertToDoubleSafe();
				goto default;
			default:
				reader_0.ThrowExceptionIfEOFBeforeExpected();
				reader_0.IncreaseCurrentLineNumberBy1();
				break;
			case CommonEnums.eDXFCodes.START_ELEMENT_0:
				return new Insert(string_, double_, double_2, double_3, double_4, double_5, double_6, double_7, double_8, double_9);
			}
		}
		throw new Exception(reader_0.CurrentLineString + " is not implemented for Insert...");
	}
}
