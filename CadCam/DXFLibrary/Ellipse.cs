using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using SteelsCAM.CadCam;
using SteelsCAM.DrawingGeometry;

namespace DXFLibrary;

public class Ellipse : Entity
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
	private double double_4;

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

	public double Ratio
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

	public double StartParameter { get; set; }

	public double EndParameter { get; set; }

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

	public Ellipse(double double_5, double double_6, double double_7, double double_8, double double_9, double double_10, double double_11, string string_3, short short_1)
		: base(CommonEnums.eDXFSections.ELLIPSE.ToString(), string_3)
	{
		dataAcceptanceList.AddRange(new int[10] { 10, 20, 11, 21, 40, 41, 42, 210, 220, 230 });
		AddReplace(10, double_5);
		AddReplace(20, double_6);
		AddReplace(11, double_7);
		AddReplace(21, double_8);
		AddReplace(40, double_9);
		AddReplace(41, double_10);
		AddReplace(42, double_11);
		AddReplace(62, short_1);
	}

	public Ellipse(double double_5, double double_6, double double_7, double double_8, double double_9, double double_10, double double_11, short short_1)
	{
		StartX = double_5;
		StartY = double_6;
		EndX = double_7;
		EndY = double_8;
		Ratio = double_9;
		StartParameter = double_10;
		EndParameter = double_11;
		Color = short_1;
		data = null;
		elements = null;
		dataAcceptanceList = null;
		elementAcceptanceList = null;
	}

	public static Ellipse DxfEllipseRead_old(Reader reader_0)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		double double_5 = 0.0;
		double double_6 = 0.0;
		double double_7 = 0.0;
		short short_ = 0;
		string string_ = string.Empty;
		while (true)
		{
			if (!Regex.IsMatch(reader_0.CurrentLineString, "^\\d*$") || !Enum.IsDefined(typeof(CommonEnums.eDXFCodes), Convert.ToInt32(reader_0.CurrentLineString)))
			{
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
				goto default;
			case CommonEnums.eDXFCodes.COLOR_62:
				short_ = reader_0.GetColor();
				goto default;
			case CommonEnums.eDXFCodes.RADIUS_40:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_5 = Reader.ReadSingle(reader_0.CurrentLineString);
				goto default;
			case CommonEnums.eDXFCodes.STYLE_6:
			case CommonEnums.eDXFCodes.Z_30:
			case CommonEnums.eDXFCodes.Z_31:
			case CommonEnums.eDXFCodes.LINE_TYPE_SCALE_48:
			case CommonEnums.eDXFCodes.ABSENT_OR_ZERO_67:
			case CommonEnums.eDXFCodes.SUBCLASS_MARKER_100:
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_X_210:
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Y_220:
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Z_230:
			case CommonEnums.eDXFCodes.OPTIONAL_370:
				reader_0.IncreaseCurrentLineNumberBy1();
				goto default;
			default:
			{
				string layerName = reader_0.GetLayerName();
				if (layerName != string.Empty)
				{
					string_ = layerName;
				}
				SteelsCAM.DrawingGeometry.PointF empty = SteelsCAM.DrawingGeometry.PointF.Empty;
				System.Drawing.PointF startXY = reader_0.GetStartXY();
				empty = new SteelsCAM.DrawingGeometry.PointF(startXY.X, startXY.Y);
				if (!empty.IsEmpty)
				{
					double_ = empty.X;
					double_2 = empty.Y;
				}
				startXY = reader_0.GetEndXY();
				empty = new SteelsCAM.DrawingGeometry.PointF(startXY.X, startXY.Y);
				if (!empty.IsEmpty)
				{
					double_3 = empty.X;
					double_4 = empty.Y;
				}
				startXY = reader_0.GetEllipseParameter();
				empty = new SteelsCAM.DrawingGeometry.PointF(startXY.X, startXY.Y);
				if (!empty.IsEmpty)
				{
					double_6 = empty.X;
					double_7 = empty.Y;
				}
				reader_0.ThrowExceptionIfEOFBeforeExpected();
				reader_0.IncreaseCurrentLineNumberBy1();
				break;
			}
			case CommonEnums.eDXFCodes.START_ELEMENT_0:
				return new Ellipse(double_, double_2, double_3, double_4, double_5, double_6, double_7, string_, short_);
			}
		}
		throw new Exception(reader_0.CurrentLineString + " is not implemented for Ellipse...");
	}

	public static Ellipse DxfEllipseReadEx(Reader reader_0)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		double double_5 = 0.0;
		double double_6 = 0.0;
		double double_7 = Math.PI * 2.0;
		short short_ = 0;
		string string_ = string.Empty;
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
				goto default;
			case CommonEnums.eDXFCodes.COLOR_62:
				short_ = reader_0.GetColor();
				goto default;
			case CommonEnums.eDXFCodes.RADIUS_40:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_5 = Reader.ReadSingle(reader_0.CurrentLineString);
				goto default;
			case CommonEnums.eDXFCodes.START_PARAM:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_6 = Reader.ReadSingle(reader_0.CurrentLineString);
				goto default;
			case CommonEnums.eDXFCodes.END_PARAM:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_7 = Reader.ReadSingle(reader_0.CurrentLineString);
				goto default;
			case CommonEnums.eDXFCodes.STYLE_6:
			case CommonEnums.eDXFCodes.Z_30:
			case CommonEnums.eDXFCodes.Z_31:
			case CommonEnums.eDXFCodes.LINE_TYPE_SCALE_48:
			case CommonEnums.eDXFCodes.OBJECT_VISIBILITY_60:
			case CommonEnums.eDXFCodes.ABSENT_OR_ZERO_67:
			case CommonEnums.eDXFCodes.SUBCLASS_MARKER_100:
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_X_210:
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Y_220:
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Z_230:
			case CommonEnums.eDXFCodes.OPTIONAL_370:
				reader_0.IncreaseCurrentLineNumberBy1();
				goto default;
			default:
			{
				string layerName = reader_0.GetLayerName();
				if (layerName != string.Empty)
				{
					string_ = layerName;
				}
				SteelsCAM.DrawingGeometry.PointF empty = SteelsCAM.DrawingGeometry.PointF.Empty;
				System.Drawing.PointF startXY = reader_0.GetStartXY();
				empty = new SteelsCAM.DrawingGeometry.PointF(startXY.X, startXY.Y);
				if (!empty.IsEmpty)
				{
					double_ = empty.X;
					double_2 = empty.Y;
				}
				startXY = reader_0.GetEndXY();
				empty = new SteelsCAM.DrawingGeometry.PointF(startXY.X, startXY.Y);
				if (!empty.IsEmpty)
				{
					double_3 = empty.X;
					double_4 = empty.Y;
				}
				reader_0.ThrowExceptionIfEOFBeforeExpected();
				reader_0.IncreaseCurrentLineNumberBy1();
				break;
			}
			case CommonEnums.eDXFCodes.START_ELEMENT_0:
				return new Ellipse(double_, double_2, double_3, double_4, double_5, double_6, double_7, string_, short_);
			}
		}
		throw new Exception(reader_0.CurrentLineString + " is not implemented for Ellipse...");
	}

	public static Ellipse DxfEllipseRead(Reader reader_0)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		double double_5 = 0.0;
		double double_6 = 0.0;
		double double_7 = Math.PI * 2.0;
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
			switch ((CommonEnums.eDXFCodes)Enum.Parse(typeof(CommonEnums.eDXFCodes), reader_0.CurrentLineString.ToString()))
			{
			case CommonEnums.eDXFCodes.HANDLE_5:
				reader_0.IncreaseCurrentLineNumberBy2();
				goto default;
			case CommonEnums.eDXFCodes.LAYER_8:
				reader_0.IncreaseCurrentLineNumberBy1();
				goto default;
			case CommonEnums.eDXFCodes.COLOR_62:
				short_ = reader_0.GetColor();
				goto default;
			case CommonEnums.eDXFCodes.RADIUS_40:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_5 = Reader.ReadSingle(reader_0.CurrentLineString);
				goto default;
			case CommonEnums.eDXFCodes.START_PARAM:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_6 = Reader.ReadSingle(reader_0.CurrentLineString);
				goto default;
			case CommonEnums.eDXFCodes.END_PARAM:
				reader_0.IncreaseCurrentLineNumberBy1();
				double_7 = Reader.ReadSingle(reader_0.CurrentLineString);
				goto default;
			case CommonEnums.eDXFCodes.STYLE_6:
			case CommonEnums.eDXFCodes.Z_30:
			case CommonEnums.eDXFCodes.Z_31:
			case CommonEnums.eDXFCodes.LINE_TYPE_SCALE_48:
			case CommonEnums.eDXFCodes.OBJECT_VISIBILITY_60:
			case CommonEnums.eDXFCodes.ABSENT_OR_ZERO_67:
			case CommonEnums.eDXFCodes.SUBCLASS_MARKER_100:
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_X_210:
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Y_220:
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Z_230:
			case CommonEnums.eDXFCodes.OPTIONAL_370:
				reader_0.IncreaseCurrentLineNumberBy1();
				goto default;
			default:
			{
				SteelsCAM.DrawingGeometry.PointF empty = SteelsCAM.DrawingGeometry.PointF.Empty;
				System.Drawing.PointF startXY = reader_0.GetStartXY();
				empty = new SteelsCAM.DrawingGeometry.PointF(startXY.X, startXY.Y);
				if (!empty.IsEmpty)
				{
					double_ = empty.X;
					double_2 = empty.Y;
				}
				startXY = reader_0.GetEndXY();
				empty = new SteelsCAM.DrawingGeometry.PointF(startXY.X, startXY.Y);
				if (!empty.IsEmpty)
				{
					double_3 = empty.X;
					double_4 = empty.Y;
				}
				reader_0.ThrowExceptionIfEOFBeforeExpected();
				reader_0.IncreaseCurrentLineNumberBy1();
				break;
			}
			case CommonEnums.eDXFCodes.START_ELEMENT_0:
				return new Ellipse(double_, double_2, double_3, double_4, double_5, double_6, double_7, short_);
			}
		}
		throw new Exception(reader_0.CurrentLineString + " is not implemented for Ellipse...");
	}
}
