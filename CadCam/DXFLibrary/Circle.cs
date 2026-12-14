using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using SteelsCAM.CadCam;
using SteelsCAM.DrawingGeometry;

namespace DXFLibrary;

public class Circle : Entity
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
	private double double_5;

	[CompilerGenerated]
	private short short_0;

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

	public double Radius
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

	public Circle(double double_6, double double_7, double double_8, string string_3, short short_1)
		: base(CommonEnums.eDXFSections.CIRCLE.ToString(), string_3)
	{
		dataAcceptanceList.AddRange(new int[9] { 39, 10, 20, 30, 40, 210, 220, 230, 5 });
		AddReplace(10, double_6);
		AddReplace(20, double_7);
		AddReplace(40, double_8);
		AddReplace(62, short_1);
	}

	public Circle(double double_6, double double_7, double double_8, short short_1)
	{
		X = double_6;
		Y = double_7;
		Radius = double_8;
		Color = short_1;
		data = null;
		elements = null;
		dataAcceptanceList = null;
		elementAcceptanceList = null;
	}

	public static Circle DxfCircleRead_old(Reader reader_0)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 1.0;
		string string_ = string.Empty;
		short short_ = 0;
		while (true)
		{
			if (!Regex.IsMatch(reader_0.CurrentLineString, "^\\d*$") || !Enum.IsDefined(typeof(CommonEnums.eDXFCodes), Convert.ToInt32(reader_0.CurrentLineString)))
			{
				if (!reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.ENDSEC))
				{
					reader_0.IncreaseCurrentLineNumberBy1();
					continue;
				}
				throw new Exception(reader_0.CurrentLineString + " is not implemented in Circle");
			}
			CommonEnums.eDXFCodes eDXFCodes = (CommonEnums.eDXFCodes)Enum.Parse(typeof(CommonEnums.eDXFCodes), reader_0.CurrentLineString.ToString());
			CommonEnums.eDXFCodes eDXFCodes2 = eDXFCodes;
			if (eDXFCodes2 <= CommonEnums.eDXFCodes.COLOR_62)
			{
				if (eDXFCodes2 == CommonEnums.eDXFCodes.START_ELEMENT_0)
				{
					break;
				}
				switch (eDXFCodes2)
				{
				case CommonEnums.eDXFCodes.COLOR_62:
					short_ = reader_0.GetColor();
					break;
				case CommonEnums.eDXFCodes.HANDLE_5:
					reader_0.IncreaseCurrentLineNumberBy2();
					break;
				}
			}
			else
			{
				switch (eDXFCodes2)
				{
				case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Z_230:
					num3 = reader_0.GetExtrusionDirectionZ();
					break;
				case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Y_220:
					num2 = reader_0.GetExtrusionDirectionY();
					break;
				case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_X_210:
					num = reader_0.GetExtrusionDirectionX();
					break;
				}
			}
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
			double r = reader_0.GetR();
			if (r != 0.0)
			{
				double_3 = r;
			}
			reader_0.ThrowExceptionIfEOFBeforeExpected();
			reader_0.IncreaseCurrentLineNumberBy1();
		}
		Circle circle = new Circle(double_, double_2, double_3, string_, short_);
		circle.AddReplace(210, num);
		circle.AddReplace(220, num2);
		circle.AddReplace(230, num3);
		return circle;
	}

	public static Circle DxfCircleReadEx(Reader reader_0)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 1.0;
		string string_ = string.Empty;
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
			string layerName;
			switch ((CommonEnums.eDXFCodes)Enum.Parse(typeof(CommonEnums.eDXFCodes), reader_0.CurrentLineString.ToString()))
			{
			case CommonEnums.eDXFCodes.HANDLE_5:
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_01d0;
			case CommonEnums.eDXFCodes.RADIUS_40:
			{
				double r = reader_0.GetR();
				if (r != 0.0)
				{
					double_3 = r;
				}
				goto IL_01d0;
			}
			case CommonEnums.eDXFCodes.Y_20:
			{
				reader_0.IncreaseCurrentLineNumberBy1();
				if (Reader.TryReadSingle(reader_0.CurrentLineString, out var result2))
				{
					double_2 = result2;
				}
				goto IL_01d0;
			}
			case CommonEnums.eDXFCodes.X_10:
			{
				reader_0.IncreaseCurrentLineNumberBy1();
				if (Reader.TryReadSingle(reader_0.CurrentLineString, out var result))
				{
					double_ = result;
				}
				goto IL_01d0;
			}
			case CommonEnums.eDXFCodes.OBJECT_VISIBILITY_60:
			case CommonEnums.eDXFCodes.ABSENT_OR_ZERO_67:
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_01d0;
			case CommonEnums.eDXFCodes.COLOR_62:
				short_ = reader_0.GetColor();
				goto IL_01d0;
			default:
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_01d0;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Z_230:
				num3 = reader_0.GetExtrusionDirectionZ();
				goto IL_01d0;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Y_220:
				num2 = reader_0.GetExtrusionDirectionY();
				goto IL_01d0;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_X_210:
				num = reader_0.GetExtrusionDirectionX();
				goto IL_01d0;
			case CommonEnums.eDXFCodes.START_ELEMENT_0:
				{
					Circle circle = new Circle(double_, double_2, double_3, string_, short_);
					circle.AddReplace(210, num);
					circle.AddReplace(220, num2);
					circle.AddReplace(230, num3);
					return circle;
				}
				IL_01d0:
				layerName = reader_0.GetLayerName();
				if (layerName != string.Empty)
				{
					string_ = layerName;
				}
				reader_0.ThrowExceptionIfEOFBeforeExpected();
				reader_0.IncreaseCurrentLineNumberBy1();
				break;
			}
		}
		throw new Exception(reader_0.CurrentLineString + " is not implemented in Circle");
	}

	public static Circle DxfCircleRead(Reader reader_0)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double extrusionX = 0.0;
		double extrusionY = 0.0;
		double extrusionZ = 1.0;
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
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_01c9;
			case CommonEnums.eDXFCodes.RADIUS_40:
			{
				double r = reader_0.GetR();
				if (r != 0.0)
				{
					double_3 = r;
				}
				goto IL_01c9;
			}
			case CommonEnums.eDXFCodes.Y_20:
			{
				reader_0.IncreaseCurrentLineNumberBy1();
				if (Reader.TryReadSingle(reader_0.CurrentLineString, out var result2))
				{
					double_2 = result2;
				}
				goto IL_01c9;
			}
			case CommonEnums.eDXFCodes.X_10:
			{
				reader_0.IncreaseCurrentLineNumberBy1();
				if (Reader.TryReadSingle(reader_0.CurrentLineString, out var result))
				{
					double_ = result;
				}
				goto IL_01c9;
			}
			case CommonEnums.eDXFCodes.OBJECT_VISIBILITY_60:
			case CommonEnums.eDXFCodes.ABSENT_OR_ZERO_67:
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_01c9;
			case CommonEnums.eDXFCodes.COLOR_62:
				short_ = reader_0.GetColor();
				goto IL_01c9;
			default:
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_01c9;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Z_230:
				extrusionZ = reader_0.GetExtrusionDirectionZ();
				goto IL_01c9;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Y_220:
				extrusionY = reader_0.GetExtrusionDirectionY();
				goto IL_01c9;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_X_210:
				extrusionX = reader_0.GetExtrusionDirectionX();
				goto IL_01c9;
			case CommonEnums.eDXFCodes.START_ELEMENT_0:
				{
					Circle circle = new Circle(double_, double_2, double_3, short_);
					circle.ExtrusionX = extrusionX;
					circle.ExtrusionY = extrusionY;
					circle.ExtrusionZ = extrusionZ;
					return circle;
				}
				IL_01c9:
				reader_0.ThrowExceptionIfEOFBeforeExpected();
				reader_0.IncreaseCurrentLineNumberBy1();
				break;
			}
		}
		throw new Exception(reader_0.CurrentLineString + " is not implemented in Circle");
	}
}
