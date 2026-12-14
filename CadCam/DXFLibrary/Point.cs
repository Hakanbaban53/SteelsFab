using System;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using SteelsCAM.CadCam;

namespace DXFLibrary;

public class Point : Entity
{
	[CompilerGenerated]
	private short short_0;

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

	public double Thickness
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

	public double ExtrusionX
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

	public double ExtrusionY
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

	public double ExtrusionZ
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

	public Point(string string_3, double double_6, double double_7, double double_8, short short_1, double double_9, double double_10, double double_11)
		: this(string_3, double_6, double_7, double_8, short_1)
	{
		method_5(new Data(210, double_9));
		method_5(new Data(220, double_10));
		method_5(new Data(230, double_11));
	}

	public Point(string string_3, double double_6, double double_7, double double_8, short short_1)
		: base(CommonEnums.eDXFSections.POINT.ToString(), string_3)
	{
		dataAcceptanceList.AddRange(new int[8] { 39, 10, 20, 30, 50, 210, 220, 230 });
		AddReplace(10, double_6);
		AddReplace(20, double_7);
		AddReplace(39, double_8);
		AddReplace(62, short_1);
	}

	public Point(double double_6, double double_7, double double_8, short short_1, double double_9, double double_10, double double_11)
	{
		data = null;
		elements = null;
		dataAcceptanceList = null;
		elementAcceptanceList = null;
		X = double_6;
		Y = double_7;
		Thickness = double_8;
		Color = short_1;
		ExtrusionX = double_9;
		ExtrusionY = double_10;
		ExtrusionZ = double_11;
	}

	public static Point DxfPointReadEx(Reader reader_0)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		string empty = string.Empty;
		short short_ = 0;
		double double_4 = 0.0;
		double double_5 = 0.0;
		double double_6 = 1.0;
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
			case CommonEnums.eDXFCodes.HANDLE_5:
				reader_0.IncreaseCurrentLineNumberBy2();
				goto case CommonEnums.eDXFCodes.STYLE_6;
			case CommonEnums.eDXFCodes.Y_20:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_2 = Reader.ReadDouble(reader_0.CurrentLineString);
				goto case CommonEnums.eDXFCodes.STYLE_6;
			case CommonEnums.eDXFCodes.X_10:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_ = Reader.ReadDouble(reader_0.CurrentLineString);
				goto case CommonEnums.eDXFCodes.STYLE_6;
			case CommonEnums.eDXFCodes.COLOR_62:
				short_ = reader_0.GetColor();
				goto case CommonEnums.eDXFCodes.STYLE_6;
			case CommonEnums.eDXFCodes.THICKNESS_39:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_3 = Reader.ReadDouble(reader_0.CurrentLineString);
				goto case CommonEnums.eDXFCodes.STYLE_6;
			default:
				reader_0.IncreaseCurrentLineNumberBy1();
				goto case CommonEnums.eDXFCodes.STYLE_6;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Z_230:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_6 = reader_0.CurrentLineString.ConvertToDoubleSafe();
				goto case CommonEnums.eDXFCodes.STYLE_6;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Y_220:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_5 = reader_0.CurrentLineString.ConvertToDoubleSafe();
				goto case CommonEnums.eDXFCodes.STYLE_6;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_X_210:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_4 = reader_0.CurrentLineString.ConvertToDoubleSafe();
				goto case CommonEnums.eDXFCodes.STYLE_6;
			case CommonEnums.eDXFCodes.STYLE_6:
				reader_0.ThrowExceptionIfEOFBeforeExpected();
				reader_0.IncreaseCurrentLineNumberBy1();
				break;
			case CommonEnums.eDXFCodes.START_ELEMENT_0:
				return new Point(empty, double_, double_2, double_3, short_, double_4, double_5, double_6);
			}
		}
		throw new Exception(reader_0.CurrentLineString + " is not implemented in Point...");
	}

	public static Point DxfPointRead(Reader reader_0)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		short short_ = 0;
		double double_4 = 0.0;
		double double_5 = 0.0;
		double double_6 = 1.0;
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
			case CommonEnums.eDXFCodes.HANDLE_5:
				reader_0.IncreaseCurrentLineNumberBy2();
				goto case CommonEnums.eDXFCodes.STYLE_6;
			case CommonEnums.eDXFCodes.Y_20:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_2 = Reader.ReadDouble(reader_0.CurrentLineString);
				goto case CommonEnums.eDXFCodes.STYLE_6;
			case CommonEnums.eDXFCodes.X_10:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_ = Reader.ReadDouble(reader_0.CurrentLineString);
				goto case CommonEnums.eDXFCodes.STYLE_6;
			case CommonEnums.eDXFCodes.COLOR_62:
				short_ = reader_0.GetColor();
				goto case CommonEnums.eDXFCodes.STYLE_6;
			case CommonEnums.eDXFCodes.THICKNESS_39:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_3 = Reader.ReadDouble(reader_0.CurrentLineString);
				goto case CommonEnums.eDXFCodes.STYLE_6;
			default:
				reader_0.IncreaseCurrentLineNumberBy1();
				goto case CommonEnums.eDXFCodes.STYLE_6;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Z_230:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_6 = reader_0.CurrentLineString.ConvertToDoubleSafe();
				goto case CommonEnums.eDXFCodes.STYLE_6;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Y_220:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_5 = reader_0.CurrentLineString.ConvertToDoubleSafe();
				goto case CommonEnums.eDXFCodes.STYLE_6;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_X_210:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_4 = reader_0.CurrentLineString.ConvertToDoubleSafe();
				goto case CommonEnums.eDXFCodes.STYLE_6;
			case CommonEnums.eDXFCodes.STYLE_6:
				reader_0.ThrowExceptionIfEOFBeforeExpected();
				reader_0.IncreaseCurrentLineNumberBy1();
				break;
			case CommonEnums.eDXFCodes.START_ELEMENT_0:
				return new Point(double_, double_2, double_3, short_, double_4, double_5, double_6);
			}
		}
		throw new Exception(reader_0.CurrentLineString + " is not implemented in Point...");
	}
}
