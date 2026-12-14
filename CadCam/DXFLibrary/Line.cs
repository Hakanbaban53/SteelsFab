using System;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using SteelsCAM.CadCam;

namespace DXFLibrary;

public class Line : Entity
{
	[CompilerGenerated]
	private double double_0;

	[CompilerGenerated]
	private double double_1;

	[CompilerGenerated]
	private double double_2;

	[CompilerGenerated]
	private double double_3;

	[CompilerGenerated]
	private short short_0;

	public double StartX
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

	public double StartY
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

	public double EndX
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

	public double EndY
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

	public Line(string string_3, double double_4, double double_5, double double_6, double double_7, short short_1, double double_8, double double_9, double double_10)
		: this(string_3, double_4, double_5, double_6, double_7, short_1)
	{
		method_5(new Data(210, double_8));
		method_5(new Data(220, double_9));
		method_5(new Data(230, double_10));
	}

	public Line(string string_3, double double_4, double double_5, double double_6, double double_7, short short_1, string string_4 = "")
		: base(CommonEnums.eDXFSections.LINE.ToString(), string_3)
	{
		dataAcceptanceList.AddRange(new int[10] { 39, 10, 20, 30, 11, 21, 31, 210, 220, 230 });
		AddReplace(10, double_4);
		AddReplace(20, double_5);
		AddReplace(11, double_6);
		AddReplace(21, double_7);
		AddReplace(62, short_1);
		if (!string.IsNullOrEmpty(string_4))
		{
			AddReplace(999, string_4);
		}
	}

	public Line(double double_4, double double_5, double double_6, double double_7, short short_1, string string_3 = "")
	{
		data = null;
		elements = null;
		dataAcceptanceList = null;
		elementAcceptanceList = null;
		StartX = double_4;
		StartY = double_5;
		EndX = double_6;
		EndY = double_7;
		Color = short_1;
		Comment = string_3;
	}

	public void setInitialPoint(double double_4, double double_5)
	{
		AddReplace(10, double_4);
		AddReplace(20, double_4);
	}

	public void setFinalPoint(double double_4, double double_5)
	{
		AddReplace(11, double_4);
		AddReplace(21, double_4);
	}

	public static Line DxfLineReadEx(Reader reader_0)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		string string_ = string.Empty;
		short short_ = 0;
		double double_5 = 0.0;
		double double_6 = 0.0;
		double double_7 = 1.0;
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
				double_2 = Reader.ReadDouble(reader_0.CurrentLineString);
				goto case CommonEnums.eDXFCodes.STYLE_6;
			case CommonEnums.eDXFCodes.Y_21:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_4 = Reader.ReadDouble(reader_0.CurrentLineString);
				goto case CommonEnums.eDXFCodes.STYLE_6;
			case CommonEnums.eDXFCodes.HANDLE_5:
				reader_0.IncreaseCurrentLineNumberBy1();
				goto case CommonEnums.eDXFCodes.STYLE_6;
			case CommonEnums.eDXFCodes.LAYER_8:
			{
				string layerName = reader_0.GetLayerName();
				if (layerName != string.Empty)
				{
					string_ = layerName;
				}
				goto case CommonEnums.eDXFCodes.STYLE_6;
			}
			case CommonEnums.eDXFCodes.X_10:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_ = Reader.ReadDouble(reader_0.CurrentLineString);
				goto case CommonEnums.eDXFCodes.STYLE_6;
			case CommonEnums.eDXFCodes.X_11:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_3 = Reader.ReadDouble(reader_0.CurrentLineString);
				goto case CommonEnums.eDXFCodes.STYLE_6;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_X_210:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_5 = reader_0.CurrentLineString.ConvertToDoubleSafe();
				goto case CommonEnums.eDXFCodes.STYLE_6;
			case CommonEnums.eDXFCodes.COLOR_62:
				short_ = reader_0.GetColor();
				goto case CommonEnums.eDXFCodes.STYLE_6;
			default:
				reader_0.IncreaseCurrentLineNumberBy1();
				goto case CommonEnums.eDXFCodes.STYLE_6;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Z_230:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_7 = reader_0.CurrentLineString.ConvertToDoubleSafe();
				goto case CommonEnums.eDXFCodes.STYLE_6;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Y_220:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_6 = reader_0.CurrentLineString.ConvertToDoubleSafe();
				goto case CommonEnums.eDXFCodes.STYLE_6;
			case CommonEnums.eDXFCodes.STYLE_6:
				reader_0.ThrowExceptionIfEOFBeforeExpected();
				reader_0.IncreaseCurrentLineNumberBy1();
				break;
			case CommonEnums.eDXFCodes.START_ELEMENT_0:
				return new Line(string_, double_, double_2, double_3, double_4, short_, double_5, double_6, double_7);
			}
		}
		throw new Exception(reader_0.CurrentLineString + " is not implemented in Line...");
	}

	public static Line DxfLineRead(Reader reader_0)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		short short_ = 0;
		string string_ = string.Empty;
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
				reader_0.IncreaseCurrentLineNumberBy1();
				goto case CommonEnums.eDXFCodes.STYLE_6;
			case CommonEnums.eDXFCodes.LAYER_8:
				reader_0.IncreaseCurrentLineNumberBy1();
				goto case CommonEnums.eDXFCodes.STYLE_6;
			case CommonEnums.eDXFCodes.X_10:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_ = Reader.ReadDouble(reader_0.CurrentLineString);
				goto case CommonEnums.eDXFCodes.STYLE_6;
			case CommonEnums.eDXFCodes.X_11:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_3 = Reader.ReadDouble(reader_0.CurrentLineString);
				goto case CommonEnums.eDXFCodes.STYLE_6;
			default:
				reader_0.IncreaseCurrentLineNumberBy1();
				goto case CommonEnums.eDXFCodes.STYLE_6;
			case CommonEnums.eDXFCodes.ERROR_999:
				reader_0.IncreaseCurrentLineNumberBy1();
				string_ = reader_0.CurrentLineString;
				goto case CommonEnums.eDXFCodes.STYLE_6;
			case CommonEnums.eDXFCodes.COLOR_62:
				short_ = reader_0.GetColor();
				goto case CommonEnums.eDXFCodes.STYLE_6;
			case CommonEnums.eDXFCodes.Y_20:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_2 = Reader.ReadDouble(reader_0.CurrentLineString);
				goto case CommonEnums.eDXFCodes.STYLE_6;
			case CommonEnums.eDXFCodes.Y_21:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_4 = Reader.ReadDouble(reader_0.CurrentLineString);
				goto case CommonEnums.eDXFCodes.STYLE_6;
			case CommonEnums.eDXFCodes.STYLE_6:
				reader_0.ThrowExceptionIfEOFBeforeExpected();
				reader_0.IncreaseCurrentLineNumberBy1();
				break;
			case CommonEnums.eDXFCodes.START_ELEMENT_0:
				return new Line(double_, double_2, double_3, double_4, short_, string_);
			}
		}
		throw new Exception(reader_0.CurrentLineString + " is not implemented in Line...");
	}
}
