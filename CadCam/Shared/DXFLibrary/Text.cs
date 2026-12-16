using System;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using SteelsCAM.CadCam;

namespace DXFLibrary;

public class Text : Entity
{
	[CompilerGenerated]
	private short short_0;

	[CompilerGenerated]
	private string string_3;

	[CompilerGenerated]
	private string string_4;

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

	[CompilerGenerated]
	private double double_9;

	[CompilerGenerated]
	private double double_10;

	[CompilerGenerated]
	private short short_1;

	[CompilerGenerated]
	private short short_2;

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

	public string TextString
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

	public string StyleName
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

	public double SecondAlignmentX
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

	public double SecondAlignmentY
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

	public double Height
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

	public double XScaleFactor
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

	public double Angle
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

	public double ObliqueAngle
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

	public double ExtrusionX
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

	public double ExtrusionY
	{
		[CompilerGenerated]
		get
		{
			return double_9;
		}
		[CompilerGenerated]
		set
		{
			double_9 = value;
		}
	}

	public double ExtrusionZ
	{
		[CompilerGenerated]
		get
		{
			return double_10;
		}
		[CompilerGenerated]
		set
		{
			double_10 = value;
		}
	}

	public short HorizontalAlignment
	{
		[CompilerGenerated]
		get
		{
			return short_1;
		}
		[CompilerGenerated]
		set
		{
			short_1 = value;
		}
	}

	public short VerticalAlignment
	{
		[CompilerGenerated]
		get
		{
			return short_2;
		}
		[CompilerGenerated]
		set
		{
			short_2 = value;
		}
	}

	public Text(string string_5, double double_11, double double_12, double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, string string_6, short short_3, string string_7, double double_19, double double_20, double double_21, short short_4, short short_5)
		: this(string_5, double_11, double_12, double_15, double_16, double_17, double_18, string_6, short_3, string_7)
	{
		AddReplace(11, double_13);
		AddReplace(21, double_14);
		AddReplace(72, short_4);
		AddReplace(73, short_5);
		AddReplace(210, double_19);
		AddReplace(220, double_20);
		AddReplace(230, double_21);
	}

	public Text(string string_5, double double_11, double double_12, double double_13, double double_14, double double_15, double double_16, string string_6, short short_3, string string_7)
		: this(string_5, double_11, double_12, double_13, double_14, double_15, double_16, string_6, short_3)
	{
		AddReplace(7, string_7);
	}

	public Text(string string_5, double double_11, double double_12, double double_13, double double_14, double double_15, double double_16, string string_6, short short_3)
		: base(CommonEnums.eDXFSections.TEXT.ToString(), string_6)
	{
		dataAcceptanceList.AddRange(new int[19]
		{
			39, 10, 20, 30, 40, 1, 50, 41, 51, 7,
			71, 72, 73, 11, 21, 31, 210, 220, 230
		});
		AddReplace(10, double_11);
		AddReplace(20, double_12);
		AddReplace(1, string_5);
		AddReplace(40, double_13);
		AddReplace(41, double_14);
		AddReplace(50, double_15);
		AddReplace(51, double_16);
		AddReplace(62, short_3);
	}

	public Text(string string_5, double double_11, double double_12, double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, short short_3, string string_6, double double_19, double double_20, double double_21, short short_4, short short_5)
	{
		data = null;
		elements = null;
		dataAcceptanceList = null;
		elementAcceptanceList = null;
		TextString = string_5;
		X = double_11;
		Y = double_12;
		SecondAlignmentX = double_13;
		SecondAlignmentY = double_14;
		Height = double_15;
		XScaleFactor = double_16;
		Angle = double_17;
		ObliqueAngle = double_18;
		Color = short_3;
		StyleName = string_6;
		ExtrusionX = double_19;
		ExtrusionY = double_20;
		ExtrusionZ = double_21;
		HorizontalAlignment = short_4;
		VerticalAlignment = short_5;
	}

	public void SetHorizontalJustification(short short_3)
	{
		AddReplace(72, short_3);
	}

	public void SetVerticalJustification(short short_3)
	{
		AddReplace(73, short_3);
	}

	public void SetSecoundAlignament(double double_11, double double_12)
	{
		AddReplace(11, double_11);
		AddReplace(21, double_12);
	}

	public static Text DxfTextReadEx(Reader reader_0)
	{
		string string_ = string.Empty;
		string string_2 = string.Empty;
		Text text = null;
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 1.0;
		double double_4 = 0.0;
		double double_5 = 0.0;
		double double_6 = 0.0;
		short short_ = 0;
		string string_3 = string.Empty;
		double double_7 = 0.0;
		double double_8 = 0.0;
		double double_9 = 1.0;
		double double_10 = 0.0;
		double double_11 = 0.0;
		short short_2 = 0;
		short short_3 = 0;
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
				double_6 = Reader.ReadSingle(reader_0.CurrentLineString);
				break;
			case CommonEnums.eDXFCodes.Y_21:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_11 = Reader.ReadSingle(reader_0.CurrentLineString);
				break;
			case CommonEnums.eDXFCodes.DEFAULT_TEXT_1:
				reader_0.IncreaseCurrentLineNumberBy1();
				string_2 = reader_0.CurrentLineStringWithoutTrim;
				break;
			case CommonEnums.eDXFCodes.TEXT_STYLE_NAME_7:
				reader_0.IncreaseCurrentLineNumberBy1();
				string_3 = reader_0.CurrentLineString;
				break;
			case CommonEnums.eDXFCodes.LAYER_8:
				reader_0.IncreaseCurrentLineNumberBy1();
				string_ = reader_0.CurrentLineString;
				break;
			case CommonEnums.eDXFCodes.X_10:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_5 = Reader.ReadSingle(reader_0.CurrentLineString);
				break;
			case CommonEnums.eDXFCodes.X_11:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_10 = Reader.ReadSingle(reader_0.CurrentLineString);
				break;
			case CommonEnums.eDXFCodes.COLOR_62:
				reader_0.IncreaseCurrentLineNumberBy1();
				short_ = Convert.ToInt16(reader_0.CurrentLineString);
				break;
			case CommonEnums.eDXFCodes.START_ANGLE_50:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_ = Reader.ReadSingle(reader_0.CurrentLineString);
				break;
			case CommonEnums.eDXFCodes.END_ANGLE_51:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_2 = Reader.ReadSingle(reader_0.CurrentLineString);
				break;
			case CommonEnums.eDXFCodes.RADIUS_40:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_4 = Reader.ReadSingle(reader_0.CurrentLineString);
				break;
			case CommonEnums.eDXFCodes.START_PARAM:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_3 = Reader.ReadSingle(reader_0.CurrentLineString);
				break;
			case CommonEnums.eDXFCodes.HZ_TEXT_JUST_72:
				reader_0.IncreaseCurrentLineNumberBy1();
				short_2 = Convert.ToInt16(reader_0.CurrentLineString);
				break;
			case CommonEnums.eDXFCodes.VT_TEXT_JUST_73:
				reader_0.IncreaseCurrentLineNumberBy1();
				short_3 = Convert.ToInt16(reader_0.CurrentLineString);
				break;
			case CommonEnums.eDXFCodes.HANDLE_5:
			case CommonEnums.eDXFCodes.THICKNESS_39:
			case CommonEnums.eDXFCodes.OPTIONAL_66:
			case CommonEnums.eDXFCodes.TEXT_FLAG_71:
			case CommonEnums.eDXFCodes.SUBCLASS_MARKER_100:
				reader_0.IncreaseCurrentLineNumberBy1();
				break;
			default:
				reader_0.IncreaseCurrentLineNumberBy1();
				break;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Z_230:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_9 = Reader.ReadSingle(reader_0.CurrentLineString);
				break;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Y_220:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_8 = Reader.ReadSingle(reader_0.CurrentLineString);
				break;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_X_210:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_7 = Reader.ReadSingle(reader_0.CurrentLineString);
				break;
			case CommonEnums.eDXFCodes.START_ELEMENT_0:
				return new Text(string_2, double_5, double_6, double_10, double_11, double_4, double_3, double_, double_2, string_, short_, string_3, double_7, double_8, double_9, short_2, short_3);
			}
			if (reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.ENDSEC))
			{
				break;
			}
			reader_0.ThrowExceptionIfEOFBeforeExpected();
			reader_0.IncreaseCurrentLineNumberBy1();
		}
		throw new Exception(reader_0.CurrentLineString + " is not implemented in Text shape...");
	}

	public static Text DxfTextRead(Reader reader_0)
	{
		string string_ = string.Empty;
		string string_2 = string.Empty;
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 1.0;
		double double_4 = 0.0;
		double double_5 = 0.0;
		double double_6 = 0.0;
		double double_7 = 0.0;
		double double_8 = 0.0;
		double double_9 = 1.0;
		double double_10 = 0.0;
		double double_11 = 0.0;
		short short_ = 0;
		short short_2 = 0;
		short short_3 = 0;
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
				double_6 = Reader.ReadSingle(reader_0.CurrentLineString);
				break;
			case CommonEnums.eDXFCodes.Y_21:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_11 = Reader.ReadSingle(reader_0.CurrentLineString);
				break;
			case CommonEnums.eDXFCodes.DEFAULT_TEXT_1:
				reader_0.IncreaseCurrentLineNumberBy1();
				string_ = reader_0.CurrentLineStringWithoutTrim;
				break;
			case CommonEnums.eDXFCodes.TEXT_STYLE_NAME_7:
				reader_0.IncreaseCurrentLineNumberBy1();
				string_2 = reader_0.CurrentLineString;
				break;
			case CommonEnums.eDXFCodes.LAYER_8:
				reader_0.IncreaseCurrentLineNumberBy1();
				break;
			case CommonEnums.eDXFCodes.X_10:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_5 = Reader.ReadSingle(reader_0.CurrentLineString);
				break;
			case CommonEnums.eDXFCodes.X_11:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_10 = Reader.ReadSingle(reader_0.CurrentLineString);
				break;
			case CommonEnums.eDXFCodes.COLOR_62:
				reader_0.IncreaseCurrentLineNumberBy1();
				short_ = Convert.ToInt16(reader_0.CurrentLineString);
				break;
			case CommonEnums.eDXFCodes.START_ANGLE_50:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_ = Reader.ReadSingle(reader_0.CurrentLineString);
				break;
			case CommonEnums.eDXFCodes.END_ANGLE_51:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_2 = Reader.ReadSingle(reader_0.CurrentLineString);
				break;
			case CommonEnums.eDXFCodes.RADIUS_40:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_4 = Reader.ReadSingle(reader_0.CurrentLineString);
				break;
			case CommonEnums.eDXFCodes.START_PARAM:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_3 = Reader.ReadSingle(reader_0.CurrentLineString);
				break;
			case CommonEnums.eDXFCodes.HZ_TEXT_JUST_72:
				reader_0.IncreaseCurrentLineNumberBy1();
				short_2 = Convert.ToInt16(reader_0.CurrentLineString);
				break;
			case CommonEnums.eDXFCodes.VT_TEXT_JUST_73:
				reader_0.IncreaseCurrentLineNumberBy1();
				short_3 = Convert.ToInt16(reader_0.CurrentLineString);
				break;
			case CommonEnums.eDXFCodes.HANDLE_5:
			case CommonEnums.eDXFCodes.THICKNESS_39:
			case CommonEnums.eDXFCodes.OPTIONAL_66:
			case CommonEnums.eDXFCodes.TEXT_FLAG_71:
			case CommonEnums.eDXFCodes.SUBCLASS_MARKER_100:
				reader_0.IncreaseCurrentLineNumberBy1();
				break;
			default:
				reader_0.IncreaseCurrentLineNumberBy1();
				break;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Z_230:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_9 = Reader.ReadSingle(reader_0.CurrentLineString);
				break;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Y_220:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_8 = Reader.ReadSingle(reader_0.CurrentLineString);
				break;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_X_210:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_7 = Reader.ReadSingle(reader_0.CurrentLineString);
				break;
			case CommonEnums.eDXFCodes.START_ELEMENT_0:
				return new Text(string_, double_5, double_6, double_10, double_11, double_4, double_3, double_, double_2, short_, string_2, double_7, double_8, double_9, short_2, short_3);
			}
			if (reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.ENDSEC))
			{
				break;
			}
			reader_0.ThrowExceptionIfEOFBeforeExpected();
			reader_0.IncreaseCurrentLineNumberBy1();
		}
		throw new Exception(reader_0.CurrentLineString + " is not implemented in Text shape...");
	}
}
