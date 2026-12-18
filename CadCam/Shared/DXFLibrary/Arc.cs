using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using SteelsCAM.CadCam;

namespace DXFLibrary;

public class Arc : Entity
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
	private double double_6;

	[CompilerGenerated]
	private double double_7;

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

	public double Radius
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

	public double StartAngle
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

	public double EndAngle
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

	public double ExtrusionX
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

	public double ExtrusionY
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

	public double ExtrusionZ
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

	public Arc(double double_8, double double_9, double double_10, double double_11, double double_12, string string_3, short short_1, string string_4 = "")
		: base(CommonEnums.eDXFSections.ARC.ToString(), string_3)
	{
		dataAcceptanceList.AddRange(new int[10] { 39, 10, 20, 30, 40, 50, 51, 210, 220, 230 });
		AddReplace(10, double_8);
		AddReplace(20, double_9);
		AddReplace(40, double_10);
		AddReplace(50, double_11);
		AddReplace(51, double_12);
		AddReplace(62, short_1);
		if (!string.IsNullOrEmpty(string_4))
		{
			AddReplace(999, string_4);
		}
	}

	public Arc(double double_8, double double_9, double double_10, double double_11, double double_12, short short_1, string string_3 = "")
	{
		X = double_8;
		Y = double_9;
		Radius = double_10;
		StartAngle = double_11;
		EndAngle = double_12;
		Color = short_1;
		data = null;
		elements = null;
		dataAcceptanceList = null;
		elementAcceptanceList = null;
		Comment = string_3;
	}

	public static Arc DxfArcReadOld(Reader reader_0)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		double double_5 = 0.0;
		short short_ = 0;
		string string_ = string.Empty;
		while (true)
		{
			if (!Regex.IsMatch(reader_0.CurrentLineString, "^\\d*$") || !Enum.IsDefined(typeof(CommonEnums.eDXFCodes), Convert.ToInt32(reader_0.CurrentLineString)))
			{
				if (!reader_0.IsSectionByCurrentLine(CommonEnums.eDXFSections.ENDSEC))
				{
					reader_0.IncreaseCurrentLineNumberBy1();
					continue;
				}
				throw new Exception(reader_0.CurrentLineNumber + " is still not implemented in Arc.");
			}
			CommonEnums.eDXFCodes eDXFCodes = (CommonEnums.eDXFCodes)Enum.Parse(typeof(CommonEnums.eDXFCodes), reader_0.CurrentLineString.ToString());
			CommonEnums.eDXFCodes eDXFCodes2 = eDXFCodes;
			if (eDXFCodes2 <= CommonEnums.eDXFCodes.HANDLE_5)
			{
				if (eDXFCodes2 == CommonEnums.eDXFCodes.START_ELEMENT_0)
				{
					break;
				}
				if (eDXFCodes2 == CommonEnums.eDXFCodes.HANDLE_5)
				{
					reader_0.IncreaseCurrentLineNumberBy2();
				}
			}
			else
			{
				switch (eDXFCodes2)
				{
				case CommonEnums.eDXFCodes.COLOR_62:
					short_ = reader_0.GetColor();
					break;
				case CommonEnums.eDXFCodes.Z_30:
					reader_0.IncreaseCurrentLineNumberBy2();
					break;
				}
			}
			string layerName = reader_0.GetLayerName();
			if (layerName != string.Empty)
			{
				string_ = layerName;
			}

			System.Drawing.PointF startXY = reader_0.GetStartXY();
			SteelsCAM.DrawingGeometry.PointF empty = new SteelsCAM.DrawingGeometry.PointF(startXY.X, startXY.Y);
			if (!empty.IsEmpty)
			{
				double_ = empty.X;
				double_2 = empty.Y;
			}
			double r = reader_0.GetR();
			if (r != 0.0)
			{
				double_3 = r;
				reader_0.IncreaseCurrentLineNumberBy1();
			}
			startXY = reader_0.GetAngleXY();
			empty = new SteelsCAM.DrawingGeometry.PointF(startXY.X, startXY.Y);
			if (!empty.IsEmpty)
			{
				double_4 = empty.X;
				double_5 = empty.Y;
			}
			reader_0.ThrowExceptionIfEOFBeforeExpected();
			reader_0.IncreaseCurrentLineNumberBy1();
		}
		return new Arc(double_, double_2, double_3, double_4, double_5, string_, short_);
	}

	public static Arc DxfArcReadEx(Reader reader_0)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		double double_5 = 0.0;
		short short_ = 0;
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 1.0;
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
			case CommonEnums.eDXFCodes.LAYER_8:
			{
				string layerName = reader_0.GetLayerName();
				if (layerName != string.Empty)
				{
					string_ = layerName;
				}
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_0284;
			}
			case CommonEnums.eDXFCodes.X_10:
			{
				System.Drawing.PointF startXY = reader_0.GetStartXY();
						SteelsCAM.DrawingGeometry.PointF empty = new SteelsCAM.DrawingGeometry.PointF(startXY.X, startXY.Y);
				if (!empty.IsEmpty)
				{
					double_ = empty.X;
					double_2 = empty.Y;
				}
				goto IL_0284;
			}
			case CommonEnums.eDXFCodes.HANDLE_5:
				reader_0.IncreaseCurrentLineNumberBy2();
				goto IL_0284;
			case CommonEnums.eDXFCodes.START_ANGLE_50:
			{
				System.Drawing.PointF angleXY = reader_0.GetAngleXY();
				SteelsCAM.DrawingGeometry.PointF pointF = new SteelsCAM.DrawingGeometry.PointF(angleXY.X, angleXY.Y);
				if (!pointF.IsEmpty)
				{
					double_4 = pointF.X;
					double_5 = pointF.Y;
				}
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_0284;
			}
			case CommonEnums.eDXFCodes.RADIUS_40:
			{
				double r = reader_0.GetR();
				if (r != 0.0)
				{
					double_3 = r;
					reader_0.IncreaseCurrentLineNumberBy1();
				}
				goto IL_0284;
			}
			case CommonEnums.eDXFCodes.Z_30:
				reader_0.IncreaseCurrentLineNumberBy2();
				goto IL_0284;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_X_210:
				num = reader_0.GetExtrusionDirectionX();
				goto IL_0284;
			case CommonEnums.eDXFCodes.COLOR_62:
				short_ = reader_0.GetColor();
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_0284;
			default:
				reader_0.IncreaseCurrentLineNumberBy2();
				goto IL_0284;
			case CommonEnums.eDXFCodes.SUBCLASS_MARKER_100:
			case CommonEnums.eDXFCodes.OPTIONAL_370:
				reader_0.IncreaseCurrentLineNumberBy2();
				goto IL_0284;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Z_230:
				num3 = reader_0.GetExtrusionDirectionZ();
				goto IL_0284;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Y_220:
				num2 = reader_0.GetExtrusionDirectionY();
				goto IL_0284;
			case CommonEnums.eDXFCodes.START_ELEMENT_0:
				{
					Arc arc = new Arc(double_, double_2, double_3, double_4, double_5, string_, short_);
					arc.AddReplace(210, num);
					arc.AddReplace(220, num2);
					arc.AddReplace(230, num3);
					return arc;
				}
				IL_0284:
				reader_0.ThrowExceptionIfEOFBeforeExpected();
				break;
			}
		}
		throw new Exception(reader_0.CurrentLineNumber + " is still not implemented in Arc.");
	}

	public static Arc DxfArcRead(Reader reader)
	{
		const string entity = "ARC";
		var arc = new Arc(0, 0, 0, 0, 0, 0) { ExtrusionZ = 1 };
		while (!reader.IsStartElement())
		{
			reader.ThrowExceptionIfEOFBeforeExpected();
			string value = reader.NextLineString;
			switch (reader.CurrentLineString)
			{
			case "10": arc.X = reader.ReadFiniteCoordinate(entity, value); break;
			case "20": arc.Y = reader.ReadFiniteCoordinate(entity, value); break;
			case "40": arc.Radius = reader.ReadFiniteCoordinate(entity, value); break;
			case "50": arc.StartAngle = reader.ReadFiniteCoordinate(entity, value); break;
			case "51": arc.EndAngle = reader.ReadFiniteCoordinate(entity, value); break;
			case "999": arc.Comment = value.Trim(); break;
			case "30":
			case "39":
			case "210":
			case "220":
				reader.RequireZeroDepth(entity, value);
				break;
			case "230": arc.ExtrusionZ = reader.ReadFiniteCoordinate(entity, value); break;
			case "62": arc.Color = short.Parse(value, CultureInfo.InvariantCulture); break;
			}
			reader.IncreaseCurrentLineNumberBy2();
		}
		return arc;
	}
}
