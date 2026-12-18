using System.Globalization;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam;

namespace DXFLibrary;

public class Vertex : Entity
{
	[CompilerGenerated]
	private double double_0;

	[CompilerGenerated]
	private double double_1;

	[CompilerGenerated]
	private double double_2;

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

	public double Bulge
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

	public Vertex(double double_3, double double_4, string string_3)
		: base(CommonEnums.eDXFSections.VERTEX.ToString(), string_3)
	{
		dataAcceptanceList.AddRange(new int[12]
		{
			10, 20, 30, 70, 40, 41, 42, 50, 71, 72,
			73, 74
		});
		AddReplace(10, double_3);
		AddReplace(20, double_4);
	}

	public Vertex(double double_3, double double_4, string string_3, double double_5)
		: base(CommonEnums.eDXFSections.VERTEX.ToString(), string_3)
	{
		dataAcceptanceList.AddRange(new int[12]
		{
			10, 20, 30, 70, 40, 41, 42, 50, 71, 72,
			73, 74
		});
		AddReplace(10, double_3);
		AddReplace(20, double_4);
		AddReplace(42, double_5);
	}

	public Vertex(double double_3, double double_4, double double_5)
	{
		data = null;
		elements = null;
		dataAcceptanceList = null;
		elementAcceptanceList = null;
		X = double_3;
		Y = double_4;
		Bulge = double_5;
	}

	public Vertex(double double_3, double double_4)
	{
		data = null;
		elements = null;
		dataAcceptanceList = null;
		elementAcceptanceList = null;
		X = double_3;
		Y = double_4;
	}

	public static Vertex DxfVertexReadEx(Reader reader_0)
	{
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		string string_ = string.Empty;
		while (true)
		{
			if (!(reader_0.CurrentLineString == "VERTEX"))
			{
				if (!(reader_0.CurrentLineString == "5") && !(reader_0.CurrentLineString == "100") && !(reader_0.CurrentLineString == "70") && !(reader_0.CurrentLineString == "71") && !(reader_0.CurrentLineString == "72") && !(reader_0.CurrentLineString == "73") && !(reader_0.CurrentLineString == "74"))
				{
					if (reader_0.CurrentLineString == "8")
					{
						reader_0.IncreaseCurrentLineNumberBy1();
						string_ = reader_0.CurrentLineString;
					}
					else if (reader_0.CurrentLineString == "10")
					{
						reader_0.IncreaseCurrentLineNumberBy1();
						double_ = Reader.ReadSingle(reader_0.CurrentLineString);
					}
					else if (reader_0.CurrentLineString == "20")
					{
						reader_0.IncreaseCurrentLineNumberBy1();
						double_2 = Reader.ReadSingle(reader_0.CurrentLineString);
					}
					else if (reader_0.CurrentLineString == "30")
					{
						reader_0.IncreaseCurrentLineNumberBy1();
					}
					else if (reader_0.CurrentLineString == "42")
					{
						reader_0.IncreaseCurrentLineNumberBy1();
						double_3 = Reader.ReadSingle(reader_0.CurrentLineString);
					}
					else if (reader_0.IsStartElement())
					{
						break;
					}
				}
				else
				{
					reader_0.IncreaseCurrentLineNumberBy1();
				}
			}
			reader_0.ThrowExceptionIfEOFBeforeExpected();
			reader_0.IncreaseCurrentLineNumberBy1();
		}
		return new Vertex(double_, double_2, string_, double_3);
	}

	public static Vertex DxfVertexRead(Reader reader) => DxfVertexRead(reader, wcsPolyline: false);

	internal static Vertex DxfVertexRead(Reader reader, bool wcsPolyline)
	{
		const string entity = "POLYLINE";
		int line = reader.FileLineNumber;
		double? x = null, y = null;
		double bulge = 0;
		while (!reader.IsStartElement())
		{
			reader.ThrowExceptionIfEOFBeforeExpected();
			string value = reader.NextLineString;
			switch (reader.CurrentLineString)
			{
			case "10": x = reader.ReadFiniteCoordinate(entity, value); break;
			case "20": y = reader.ReadFiniteCoordinate(entity, value); break;
			case "30": reader.RequireZeroDepth(entity, value); break;
			case "40":
			case "41":
				reader.RequireZeroPolylineWidth(entity, value);
				break;
			case "42": bulge = reader.ReadFiniteCoordinate(entity, value); break;
			case "70":
				const int wcsVertexFlag = 32;
				if (!short.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out short flags) ||
					(flags & ~(wcsPolyline ? wcsVertexFlag : 0)) != 0)
					throw Reader.InvalidPolyline(entity, line);
				break;
			}
			reader.IncreaseCurrentLineNumberBy2();
		}
		if (!x.HasValue || !y.HasValue || (wcsPolyline && bulge != 0))
			throw Reader.InvalidPolyline(entity, line);
		return new Vertex(x.Value, y.Value, bulge);
	}
}
