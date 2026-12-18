using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using SteelsCAM.Localization;

namespace DXFLibrary;

public abstract class Entity : Element
{
	[CompilerGenerated]
	private string string_2;

	public string Comment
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

	public string layer
	{
		get
		{
			return (string)method_10(8).data;
		}
		set
		{
			AddReplace(8, string_0);
		}
	}

	public Entity(string string_3, string string_4)
	{
		dataAcceptanceList.AddRange(new int[17]
		{
			0, 5, 102, 330, 360, 100, 67, 410, 8, 6,
			62, 370, 48, 60, 92, 310, 999
		});
		data_0 = new Data(0, string_3);
		method_5(new Data(8, string_4));
	}

	public Entity()
	{
	}

	public static Entity ReadEntity(Reader reader)
	{
		reader.IncreaseCurrentLineNumberBy1();
		string type = reader.CurrentLineString;
		int line = reader.FileLineNumber + 1;
		if (reader.IsEndSection())
			return null;
		reader.ThrowExceptionIfEOFBeforeExpected();
		reader.IncreaseCurrentLineNumberBy1();
		return type switch
		{
			"LINE" => Line.DxfLineRead(reader),
			"ARC" => Arc.DxfArcRead(reader),
			"CIRCLE" => Circle.DxfCircleRead(reader),
			"TEXT" => Text.DxfTextRead(reader),
			"SPLINE" => SpLine.DxfSpLineRead(reader),
			"POLYLINE" => PolyLine.DxfPolyLineRead(reader),
			"LWPOLYLINE" => LWPolyLine.DxfLWPolyLineRead(reader),
			"ELLIPSE" => Ellipse.DxfEllipseRead(reader),
			"INSERT" => Insert.DxfInsertRead(reader),
			"DIMENSION" => Dimension.DxfDimensionRead(reader),
			"MTEXT" => MText.DxfTextRead(reader),
			"POINT" => Point.DxfPointRead(reader),
			_ => ReadUnconvertedRecord(reader, type, line)
		};
	}

	private static Entity ReadUnconvertedRecord(Reader reader, string type, int line)
	{
		while (!reader.IsStartElement())
		{
			reader.ThrowExceptionIfEOFBeforeExpected();
			reader.IncreaseCurrentLineNumberBy2();
		}
		return type is "SEQEND" or "VIEWPORT" ? null : new UnsupportedEntity(type, line);
	}
}

internal sealed class UnsupportedEntity(string entityType, int line) : Entity
{
	internal string EntityType => entityType;

	internal InvalidDataException ImportError() =>
		new(string.Format(CultureInfo.CurrentCulture, LocalizedText.Get("DxfImport.UnsupportedEntity"), entityType, line));
}
