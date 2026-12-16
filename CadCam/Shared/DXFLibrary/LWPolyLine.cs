using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using SteelsCAM.CadCam;
using SteelsCAM.DrawingGeometry;

namespace DXFLibrary;

public class LWPolyLine : Entity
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
	private List<Vertex> list_0;

	[CompilerGenerated]
	private int int_0;

	[CompilerGenerated]
	private double[] double_3;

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

	public double ExtrusionX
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

	public double ExtrusionY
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

	public double ExtrusionZ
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

	public List<Vertex> Vertices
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

	public int PolyLineFlag
	{
		[CompilerGenerated]
		get
		{
			return int_0;
		}
		[CompilerGenerated]
		set
		{
			int_0 = value;
		}
	}

	public double[] Bulges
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

	public LWPolyLine(string string_3, short short_1, double double_4, double double_5, double double_6)
		: this(string_3, short_1)
	{
		method_5(new Data(210, double_4));
		method_5(new Data(220, double_5));
		method_5(new Data(230, double_6));
	}

	public LWPolyLine(string string_3, short short_1)
		: base(CommonEnums.eDXFSections.LWPOLYLINE.ToString(), string_3)
	{
		dataAcceptanceList.AddRange(new int[19]
		{
			66, 43, 38, 10, 20, 30, 39, 70, 40, 41,
			42, 71, 72, 73, 74, 75, 210, 220, 230
		});
		method_0(new SeqEnd(string_3));
		AddReplace(62, short_1);
		AddReplace(66, (short)1);
	}

	public LWPolyLine(short short_1)
	{
		Color = short_1;
		data = null;
		elements = null;
		dataAcceptanceList = null;
		elementAcceptanceList = null;
	}

	public void InsertVertex(Vertex vertex_0)
	{
		if (Vertices == null)
		{
			Vertices = new List<Vertex>();
		}
		Vertices.Add(vertex_0);
	}

	public void AddVertex(Vertex vertex_0)
	{
		method_1(method_4() - 1, vertex_0);
	}

	public void AddVertex(double double_4, double double_5)
	{
		AddVertex(new Vertex(double_4, double_5, layer));
	}

	public static LWPolyLine DxfLWPolyLineReadOld(Reader reader_0)
	{
		string string_ = string.Empty;
		LWPolyLine lWPolyLine = null;
		Vertex vertex = null;
		bool flag = false;
		short short_ = 0;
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
			case CommonEnums.eDXFCodes.LAYER_8:
				if (!flag)
				{
					reader_0.IncreaseCurrentLineNumberBy1();
					string_ = reader_0.CurrentLineString;
					lWPolyLine = new LWPolyLine(string_, short_);
				}
				goto default;
			case CommonEnums.eDXFCodes.POLYLINE_FLAG_70:
				reader_0.IncreaseCurrentLineNumberBy1();
				lWPolyLine.PolyLineFlag = Convert.ToInt16(reader_0.CurrentLineString);
				goto default;
			case CommonEnums.eDXFCodes.COLOR_62:
				short_ = reader_0.GetColor();
				goto default;
			case CommonEnums.eDXFCodes.STYLE_6:
			case CommonEnums.eDXFCodes.ELEVATION_38:
			case CommonEnums.eDXFCodes.SUBCLASS_MARKER_100:
			case CommonEnums.eDXFCodes.OPTIONAL_370:
				reader_0.IncreaseCurrentLineNumberBy1();
				goto default;
			default:
				if (reader_0.CurrentLineString == Convert.ToString(Convert.ToInt16(CommonEnums.eDXFCodes.NO_OF_VERTEXES_90)))
				{
					reader_0.IncreaseCurrentLineNumberBy1();
					Convert.ToInt16(reader_0.CurrentLineString);
				}
				else
				{
					SteelsCAM.DrawingGeometry.PointF empty = SteelsCAM.DrawingGeometry.PointF.Empty;
					System.Drawing.PointF startXY = reader_0.GetStartXY();
					empty = new SteelsCAM.DrawingGeometry.PointF(startXY.X, startXY.Y);
					if (!empty.IsEmpty)
					{
						flag = true;
						vertex = new Vertex(empty.X, empty.Y, string_);
						lWPolyLine.AddVertex(vertex);
					}
				}
				reader_0.ThrowExceptionIfEOFBeforeExpected();
				if (!flag)
				{
					reader_0.IncreaseCurrentLineNumberBy1();
				}
				break;
			case CommonEnums.eDXFCodes.START_ELEMENT_0:
				return lWPolyLine;
			}
		}
		throw new Exception(reader_0.CurrentLineString + " is not implemented in LWPolyline shape...");
	}

	public static LWPolyLine DxfLWPolyLineReadEx(Reader reader_0)
	{
		string string_ = string.Empty;
		LWPolyLine lWPolyLine = null;
		Vertex vertex = null;
		int num = -1;
		short num2 = 0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 1.0;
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
				goto IL_02a0;
			case CommonEnums.eDXFCodes.LAYER_8:
				reader_0.IncreaseCurrentLineNumberBy1();
				string_ = reader_0.CurrentLineString;
				lWPolyLine = new LWPolyLine(string_, num2);
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_02a0;
			case CommonEnums.eDXFCodes.X_10:
			{
				num++;
				SteelsCAM.DrawingGeometry.PointF empty = SteelsCAM.DrawingGeometry.PointF.Empty;
				System.Drawing.PointF startXY = reader_0.GetStartXY();
				empty = new SteelsCAM.DrawingGeometry.PointF(startXY.X, startXY.Y);
				if (!empty.IsEmpty)
				{
					vertex = new Vertex(empty.X, empty.Y, string_);
					lWPolyLine.AddVertex(vertex);
				}
				goto IL_02a0;
			}
			case CommonEnums.eDXFCodes.POLYLINE_FLAG_70:
				reader_0.IncreaseCurrentLineNumberBy1();
				lWPolyLine.PolyLineFlag = Convert.ToInt16(reader_0.CurrentLineString);
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_02a0;
			case CommonEnums.eDXFCodes.COLOR_62:
				num2 = reader_0.GetColor();
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_02a0;
			case CommonEnums.eDXFCodes.END_PARAM:
				reader_0.IncreaseCurrentLineNumberBy1();
				lWPolyLine.Bulges[num] = Reader.ReadDouble(reader_0.CurrentLineString);
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_02a0;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_X_210:
				reader_0.IncreaseCurrentLineNumberBy1();
				num3 = reader_0.CurrentLineString.ConvertToDoubleSafe();
				goto IL_02a0;
			case CommonEnums.eDXFCodes.NO_OF_VERTEXES_90:
			{
				reader_0.IncreaseCurrentLineNumberBy1();
				int num6 = Convert.ToInt16(reader_0.CurrentLineString);
				lWPolyLine.Bulges = new double[num6];
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_02a0;
			}
			default:
				reader_0.IncreaseCurrentLineNumberBy2();
				goto IL_02a0;
			case CommonEnums.eDXFCodes.STYLE_6:
			case CommonEnums.eDXFCodes.ELEVATION_38:
			case CommonEnums.eDXFCodes.CONSTANTWIDTH:
			case CommonEnums.eDXFCodes.SUBCLASS_MARKER_100:
			case CommonEnums.eDXFCodes.OPTIONAL_370:
				reader_0.IncreaseCurrentLineNumberBy2();
				goto IL_02a0;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Z_230:
				reader_0.IncreaseCurrentLineNumberBy1();
				num5 = reader_0.CurrentLineString.ConvertToDoubleSafe();
				goto IL_02a0;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Y_220:
				reader_0.IncreaseCurrentLineNumberBy1();
				num4 = reader_0.CurrentLineString.ConvertToDoubleSafe();
				goto IL_02a0;
			case CommonEnums.eDXFCodes.START_ELEMENT_0:
				{
					if (num2 != 0)
					{
						lWPolyLine.AddReplace(62, num2);
					}
					lWPolyLine.AddReplace(210, num3);
					lWPolyLine.AddReplace(220, num4);
					lWPolyLine.AddReplace(230, num5);
					return lWPolyLine;
				}
				IL_02a0:
				reader_0.ThrowExceptionIfEOFBeforeExpected();
				break;
			}
		}
		throw new Exception(reader_0.CurrentLineString + " is not implemented in LWPolyline shape...");
	}

	public static LWPolyLine DxfLWPolyLineRead(Reader reader_0)
	{
		LWPolyLine lWPolyLine = null;
		int num = -1;
		short num2 = 0;
		double extrusionX = 0.0;
		double extrusionY = 0.0;
		double extrusionZ = 1.0;
		string comment = string.Empty;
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
			case CommonEnums.eDXFCodes.LAYER_8:
				reader_0.IncreaseCurrentLineNumberBy1();
				lWPolyLine = new LWPolyLine(num2);
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_02b3;
			case CommonEnums.eDXFCodes.X_10:
			{
				num++;
				System.Drawing.PointF startXY = reader_0.GetStartXY();
				SteelsCAM.DrawingGeometry.PointF pointF = new SteelsCAM.DrawingGeometry.PointF(startXY.X, startXY.Y);
				if (!pointF.IsEmpty)
				{
					lWPolyLine.InsertVertex(new Vertex(pointF.X, pointF.Y));
				}
				goto IL_02b3;
			}
			case CommonEnums.eDXFCodes.POLYLINE_FLAG_70:
				reader_0.IncreaseCurrentLineNumberBy1();
				lWPolyLine.PolyLineFlag = Convert.ToInt16(reader_0.CurrentLineString);
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_02b3;
			case CommonEnums.eDXFCodes.COLOR_62:
				reader_0.IncreaseCurrentLineNumberBy1();
				num2 = Convert.ToInt16(reader_0.CurrentLineString);
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_02b3;
			case CommonEnums.eDXFCodes.END_PARAM:
				reader_0.IncreaseCurrentLineNumberBy1();
				lWPolyLine.Bulges[num] = Reader.ReadDouble(reader_0.CurrentLineString);
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_02b3;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_X_210:
				reader_0.IncreaseCurrentLineNumberBy1();
				extrusionX = reader_0.CurrentLineString.ConvertToDoubleSafe();
				goto IL_02b3;
			case CommonEnums.eDXFCodes.NO_OF_VERTEXES_90:
			{
				reader_0.IncreaseCurrentLineNumberBy1();
				int num3 = Convert.ToInt16(reader_0.CurrentLineString);
				lWPolyLine.Bulges = new double[num3];
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_02b3;
			}
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Z_230:
				reader_0.IncreaseCurrentLineNumberBy1();
				extrusionZ = reader_0.CurrentLineString.ConvertToDoubleSafe();
				goto IL_02b3;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Y_220:
				reader_0.IncreaseCurrentLineNumberBy1();
				extrusionY = reader_0.CurrentLineString.ConvertToDoubleSafe();
				goto IL_02b3;
			default:
				reader_0.IncreaseCurrentLineNumberBy2();
				goto IL_02b3;
			case CommonEnums.eDXFCodes.ERROR_999:
				reader_0.IncreaseCurrentLineNumberBy1();
				comment = reader_0.CurrentLineString;
				goto IL_02b3;
			case CommonEnums.eDXFCodes.HANDLE_5:
			case CommonEnums.eDXFCodes.STYLE_6:
			case CommonEnums.eDXFCodes.ELEVATION_38:
			case CommonEnums.eDXFCodes.CONSTANTWIDTH:
			case CommonEnums.eDXFCodes.SUBCLASS_MARKER_100:
			case CommonEnums.eDXFCodes.OPTIONAL_370:
				reader_0.IncreaseCurrentLineNumberBy2();
				goto IL_02b3;
			case CommonEnums.eDXFCodes.START_ELEMENT_0:
				{
					if (num2 != 0)
					{
						lWPolyLine.Color = num2;
					}
					lWPolyLine.ExtrusionX = extrusionX;
					lWPolyLine.ExtrusionY = extrusionY;
					lWPolyLine.ExtrusionZ = extrusionZ;
					lWPolyLine.Comment = comment;
					return lWPolyLine;
				}
				IL_02b3:
				reader_0.ThrowExceptionIfEOFBeforeExpected();
				break;
			}
		}
		throw new Exception(reader_0.CurrentLineString + " is not implemented in LWPolyline shape...");
	}
}
