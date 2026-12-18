using System;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam;

namespace DXFLibrary;

public class Block : Element
{
	[CompilerGenerated]
	private string string_2;

	public string BlockName
	{
		[CompilerGenerated]
		get
		{
			return string_2;
		}
		[CompilerGenerated]
		set
		{
			string_2 = value;
		}
	}

	internal UnitPoint BasePoint => new(Convert.ToDouble(method_10(10).data), Convert.ToDouble(method_10(20).data));
	internal double Elevation => Convert.ToDouble(method_10(30).data);

	public Block()
	{
		dataAcceptanceList.AddRange(new int[14]
		{
			0, 5, 102, 330, 100, 8, 70, 10, 20, 30,
			3, 1, 4, 2
		});
		data_0 = new Data(0, CommonEnums.eDXFSections.BLOCK.ToString());
	}

	public Block(string string_3)
		: base(string_3)
	{
	}

	public void SetEndBlk(EndBlk endBlk_0)
	{
		if (elements.Count > 0 && ((Element)elements[elements.Count - 1]).Name == CommonEnums.eDXFSections.ENDBLK.ToString())
		{
			elements.RemoveAt(data.Count - 1);
		}
		elements.Add(endBlk_0);
	}

	public void AddEntity(Entity entity_0)
	{
		if (data.Count == 0)
		{
			elements.Add(entity_0);
		}
		else
		{
			elements.Insert(elements.Count - 1, entity_0);
		}
	}

	public void SetLayer(string string_3)
	{
		LayerName = string_3;
		int num = method_9(8);
		if (num > -1)
		{
			data.RemoveAt(num);
			data.Insert(num, new Data(8, string_3));
		}
		else
		{
			data.Add(new Data(8, string_3));
		}
	}

	public void SetPosition(double double_0, double double_1, double double_2)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		Data data2 = default;
		Data data3 = default;
		foreach (Data datum in data)
		{
			if (datum.code == 10)
			{
				data2 = datum;
				flag = true;
			}
			if (datum.code == 20)
			{
				data3 = datum;
				flag2 = true;
			}
			if (datum.code == 30)
			{
				flag3 = true;
			}
		}
		if (flag)
		{
			data2.data = double_0;
		}
		else
		{
			data2.code = 10;
			data2.data = double_0;
			data.Add(data2);
		}
		if (flag2)
		{
			data3.data = double_1;
		}
		else
		{
			data3.code = 20;
			data3.data = double_1;
			data.Add(data3);
		}
		if (!flag3)
		{
			data3.code = 30;
			data3.data = double_1;
			data.Add(data3);
		}
	}

	public void SetName(string string_3)
	{
		BlockName = string_3;
		AddReplace(2, string_3);
	}

	public void SetHandle(string string_3)
	{
		AddReplace(5, string_3);
	}

	public void SetFlag(short short_0)
	{
		AddReplace(70, short_0);
	}

	public static Block ReadBlock(Block block_0, Reader reader_0)
	{
		block_0 = new Block();
		while (true)
		{
			switch (reader_0.CurrentLineString)
			{
			default:
				reader_0.IncreaseCurrentLineNumberBy1();
				break;
			case "2":
			case "3":
				reader_0.IncreaseCurrentLineNumberBy1();
				block_0.SetName(reader_0.CurrentLineString);
				break;
			case "5":
				reader_0.IncreaseCurrentLineNumberBy1();
				block_0.SetHandle(reader_0.CurrentLineString);
				break;
			case "8":
				reader_0.IncreaseCurrentLineNumberBy1();
				block_0.SetLayer(reader_0.CurrentLineString);
				break;
			case "10":
			case "20":
			case "30":
				int code = int.Parse(reader_0.CurrentLineString);
				block_0.AddReplace(code, reader_0.ReadFiniteCoordinate("BLOCK", reader_0.NextLineString));
				reader_0.IncreaseCurrentLineNumberBy1();
				break;
			case "LINE":
				reader_0.IncreaseCurrentLineNumberBy1();
				block_0.method_0(Line.DxfLineRead(reader_0));
				continue;
			case "CIRCLE":
				reader_0.IncreaseCurrentLineNumberBy1();
				block_0.method_0(Circle.DxfCircleRead(reader_0));
				continue;
			case "ARC":
				reader_0.IncreaseCurrentLineNumberBy1();
				block_0.method_0(Arc.DxfArcRead(reader_0));
				continue;
			case "POLYLINE":
				block_0.method_0(PolyLine.DxfPolyLineRead(reader_0));
				break;
			case "TEXT":
				block_0.method_0(Text.DxfTextRead(reader_0));
				break;
			case "VERTEX":
				block_0.method_0(Vertex.DxfVertexRead(reader_0));
				break;
			case "LWPOLYLINE":
				block_0.method_0(LWPolyLine.DxfLWPolyLineRead(reader_0));
				break;
			case "ELLIPSE":
				block_0.method_0(Ellipse.DxfEllipseRead(reader_0));
				break;
			case "DIMENSION":
				block_0.method_0(Dimension.DxfDimensionRead(reader_0));
				break;
			case "MTEXT":
				block_0.method_0(MText.DxfTextRead(reader_0));
				break;
			case "POINT":
				block_0.method_0(Point.DxfPointRead(reader_0));
				break;
			case "SPLINE":
				block_0.method_0(SpLine.DxfSpLineRead(reader_0));
				break;
			case "INSERT":
				reader_0.IncreaseCurrentLineNumberBy1();
				block_0.method_0(Insert.DxfInsertRead(reader_0));
				// The reader is at the next record's group code.
				continue;
			case "0":
				if (reader_0.IsSectionByNextLine(CommonEnums.eDXFSections.ENDBLK))
				{
					return block_0;
				}
				break;
			case "SOLID":
				reader_0.IncreaseCurrentLineNumberBy1();
				break;
			case "ENDBLK":
				return block_0;
			}
			reader_0.ThrowExceptionIfEOFBeforeExpected();
			reader_0.IncreaseCurrentLineNumberBy1();
		}
	}
}
