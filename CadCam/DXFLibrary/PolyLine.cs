using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using SteelsCAM.CadCam;
using SteelsCAM.DrawingGeometry;

namespace DXFLibrary;

public class PolyLine : Entity
{
	private int int_0;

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
		get
		{
			return int_0;
		}
		set
		{
			int_0 = value;
		}
	}

	public PolyLine(string string_3, short short_1, double double_3, double double_4, double double_5)
		: this(string_3, short_1)
	{
		method_5(new Data(210, double_3));
		method_5(new Data(220, double_4));
		method_5(new Data(230, double_5));
	}

	public PolyLine(string string_3, short short_1)
		: base(CommonEnums.eDXFSections.POLYLINE.ToString(), string_3)
	{
		dataAcceptanceList.AddRange(new int[17]
		{
			66, 10, 20, 30, 39, 70, 40, 41, 71, 72,
			73, 74, 75, 210, 220, 230, 66
		});
		method_0(new SeqEnd(string_3));
		AddReplace(62, short_1);
		AddReplace(66, (short)1);
	}

	public PolyLine(short short_1)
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

	public void AddVertex(double double_3, double double_4)
	{
		AddVertex(new Vertex(double_3, double_4, layer));
	}

	public static PolyLine DxfPolyLineReadOld(Reader reader_0)
	{
		string empty = string.Empty;
		PolyLine polyLine = null;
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
			case CommonEnums.eDXFCodes.START_ELEMENT_0:
				if (reader_0.IsSectionByNextLine(CommonEnums.eDXFSections.VERTEX))
				{
					flag = true;
					reader_0.IncreaseCurrentLineNumberBy2();
					Vertex vertex_ = Vertex.DxfVertexRead(reader_0);
					polyLine.AddVertex(vertex_);
					goto default;
				}
				return polyLine;
			case CommonEnums.eDXFCodes.LAYER_8:
				if (!flag)
				{
					reader_0.IncreaseCurrentLineNumberBy1();
					empty = reader_0.CurrentLineString;
					polyLine = new PolyLine(empty, short_);
				}
				goto default;
			case CommonEnums.eDXFCodes.COLOR_62:
				short_ = reader_0.GetColor();
				goto default;
			case CommonEnums.eDXFCodes.X_10:
			case CommonEnums.eDXFCodes.Y_20:
			case CommonEnums.eDXFCodes.Z_30:
			case CommonEnums.eDXFCodes.OPTIONAL_66:
			case CommonEnums.eDXFCodes.SUBCLASS_MARKER_100:
			case CommonEnums.eDXFCodes.OPTIONAL_370:
				reader_0.IncreaseCurrentLineNumberBy1();
				goto default;
			case CommonEnums.eDXFCodes.POLYLINE_FLAG_70:
				reader_0.IncreaseCurrentLineNumberBy1();
				polyLine.PolyLineFlag = Convert.ToInt16(reader_0.CurrentLineString);
				goto default;
			default:
			{
				SteelsCAM.DrawingGeometry.PointF empty2 = SteelsCAM.DrawingGeometry.PointF.Empty;
				System.Drawing.PointF lineWidth = reader_0.GetLineWidth();
				empty2 = new SteelsCAM.DrawingGeometry.PointF(lineWidth.X, lineWidth.Y);
				if (!empty2.IsEmpty)
				{
					_ = empty2.X;
					_ = empty2.Y;
				}
				reader_0.ThrowExceptionIfEOFBeforeExpected();
				if (!reader_0.IsStartElement() || !reader_0.IsSectionByNextLine(CommonEnums.eDXFSections.VERTEX))
				{
					reader_0.IncreaseCurrentLineNumberBy1();
				}
				break;
			}
			}
		}
		throw new Exception(reader_0.CurrentLineString + " is not implemented in Polyline shape...");
	}

	public static PolyLine DxfPolyLineReadEx(Reader reader_0)
	{
		string empty = string.Empty;
		PolyLine polyLine = null;
		bool flag = false;
		short num = 0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 1.0;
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
				if (!flag)
				{
					reader_0.IncreaseCurrentLineNumberBy1();
					empty = reader_0.CurrentLineString;
					polyLine = new PolyLine(empty, num);
					reader_0.IncreaseCurrentLineNumberBy1();
				}
				goto IL_029e;
			case CommonEnums.eDXFCodes.HANDLE_5:
				reader_0.IncreaseCurrentLineNumberBy2();
				goto IL_029e;
			case CommonEnums.eDXFCodes.START_ELEMENT_0:
				if (reader_0.IsSectionByNextLine(CommonEnums.eDXFSections.VERTEX))
				{
					flag = true;
					reader_0.IncreaseCurrentLineNumberBy2();
					Vertex vertex_ = Vertex.DxfVertexRead(reader_0);
					polyLine.AddVertex(vertex_);
					goto IL_029e;
				}
				if (num != 0)
				{
					polyLine.AddReplace(62, num);
				}
				polyLine.AddReplace(210, num2);
				polyLine.AddReplace(220, num3);
				polyLine.AddReplace(230, num4);
				return polyLine;
			case CommonEnums.eDXFCodes.COLOR_62:
				num = reader_0.GetColor();
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_029e;
			case CommonEnums.eDXFCodes.RADIUS_40:
			{
				SteelsCAM.DrawingGeometry.PointF empty2 = SteelsCAM.DrawingGeometry.PointF.Empty;
				System.Drawing.PointF lineWidth = reader_0.GetLineWidth();
				empty2 = new SteelsCAM.DrawingGeometry.PointF(lineWidth.X, lineWidth.Y);
				if (!empty2.IsEmpty)
				{
					_ = empty2.X;
					_ = empty2.Y;
				}
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_029e;
			}
			case CommonEnums.eDXFCodes.POLYLINE_FLAG_70:
				reader_0.IncreaseCurrentLineNumberBy1();
				polyLine.PolyLineFlag = Convert.ToInt16(reader_0.CurrentLineString);
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_029e;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Y_220:
				reader_0.IncreaseCurrentLineNumberBy1();
				num3 = reader_0.CurrentLineString.ConvertToDoubleSafe();
				goto IL_029e;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_X_210:
				reader_0.IncreaseCurrentLineNumberBy1();
				num2 = reader_0.CurrentLineString.ConvertToDoubleSafe();
				goto IL_029e;
			default:
				reader_0.IncreaseCurrentLineNumberBy2();
				goto IL_029e;
			case CommonEnums.eDXFCodes.X_10:
			case CommonEnums.eDXFCodes.Y_20:
			case CommonEnums.eDXFCodes.Z_30:
			case CommonEnums.eDXFCodes.OBJECT_VISIBILITY_60:
			case CommonEnums.eDXFCodes.OPTIONAL_66:
			case CommonEnums.eDXFCodes.ABSENT_OR_ZERO_67:
			case CommonEnums.eDXFCodes.HOOK_LINE:
			case CommonEnums.eDXFCodes.SUBCLASS_MARKER_100:
			case CommonEnums.eDXFCodes.OPTIONAL_370:
				reader_0.IncreaseCurrentLineNumberBy2();
				goto IL_029e;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Z_230:
				{
					reader_0.IncreaseCurrentLineNumberBy1();
					num4 = reader_0.CurrentLineString.ConvertToDoubleSafe();
					goto IL_029e;
				}
				IL_029e:
				reader_0.ThrowExceptionIfEOFBeforeExpected();
				break;
			}
		}
		throw new Exception(reader_0.CurrentLineString + " is not implemented in Polyline shape...");
	}

	public static PolyLine DxfPolyLineRead(Reader reader_0)
	{
		PolyLine polyLine = new PolyLine(0);
		short num = 0;
		double extrusionX = 0.0;
		double extrusionY = 0.0;
		double extrusionZ = 1.0;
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
			case CommonEnums.eDXFCodes.HANDLE_5:
				reader_0.IncreaseCurrentLineNumberBy2();
				goto IL_0251;
			case CommonEnums.eDXFCodes.START_ELEMENT_0:
				if (reader_0.IsSectionByNextLine(CommonEnums.eDXFSections.VERTEX))
				{
					reader_0.IncreaseCurrentLineNumberBy2();
					polyLine.InsertVertex(Vertex.DxfVertexRead(reader_0));
					goto IL_0251;
				}
				if (num != 0)
				{
					polyLine.Color = num;
				}
				polyLine.ExtrusionX = extrusionX;
				polyLine.ExtrusionY = extrusionY;
				polyLine.ExtrusionZ = extrusionZ;
				return polyLine;
			case CommonEnums.eDXFCodes.COLOR_62:
				num = reader_0.GetColor();
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_0251;
			case CommonEnums.eDXFCodes.RADIUS_40:
				reader_0.IncreaseCurrentLineNumberBy2();
				reader_0.IncreaseCurrentLineNumberBy2();
				goto IL_0251;
			case CommonEnums.eDXFCodes.POLYLINE_FLAG_70:
				reader_0.IncreaseCurrentLineNumberBy1();
				polyLine.PolyLineFlag = Convert.ToInt16(reader_0.CurrentLineString);
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_0251;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Y_220:
				reader_0.IncreaseCurrentLineNumberBy1();
				extrusionY = reader_0.CurrentLineString.ConvertToDoubleSafe();
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_0251;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_X_210:
				reader_0.IncreaseCurrentLineNumberBy1();
				extrusionX = reader_0.CurrentLineString.ConvertToDoubleSafe();
				reader_0.IncreaseCurrentLineNumberBy1();
				goto IL_0251;
			default:
				reader_0.IncreaseCurrentLineNumberBy2();
				goto IL_0251;
			case CommonEnums.eDXFCodes.X_10:
			case CommonEnums.eDXFCodes.Y_20:
			case CommonEnums.eDXFCodes.Z_30:
			case CommonEnums.eDXFCodes.OBJECT_VISIBILITY_60:
			case CommonEnums.eDXFCodes.OPTIONAL_66:
			case CommonEnums.eDXFCodes.ABSENT_OR_ZERO_67:
			case CommonEnums.eDXFCodes.HOOK_LINE:
			case CommonEnums.eDXFCodes.SUBCLASS_MARKER_100:
			case CommonEnums.eDXFCodes.OPTIONAL_370:
				reader_0.IncreaseCurrentLineNumberBy2();
				goto IL_0251;
			case CommonEnums.eDXFCodes.EXTRUSION_DIRECTION_Z_230:
				{
					reader_0.IncreaseCurrentLineNumberBy1();
					extrusionZ = reader_0.CurrentLineString.ConvertToDoubleSafe();
					reader_0.IncreaseCurrentLineNumberBy1();
					goto IL_0251;
				}
				IL_0251:
				reader_0.ThrowExceptionIfEOFBeforeExpected();
				break;
			}
		}
		throw new Exception(reader_0.CurrentLineString + " is not implemented in Polyline shape...");
	}
}
