using System.Globalization;
using SteelsCAM.CadCam;

namespace DXFLibrary;

public class Layer : TableEntry
{
	public const string DefaultLayer = "0";

	internal bool IsOff => method_10(62).data is short color && color < 0;
	internal bool IsFrozen => method_10(70).data is short flags && (flags & 1) != 0;

	internal bool IsLocked => method_10(70).data is short flags && (flags & 4) != 0;

	public Layer(string string_2, short short_0, string string_3)
		: base(CommonEnums.eDXFSections.LAYER.ToString())
	{
		dataAcceptanceList.AddRange(new int[7] { 2, 70, 62, 6, 290, 370, 390 });
		AddReplace(70, (short)0);
		AddReplace(2, string_2);
		AddReplace(62, short_0);
		AddReplace(6, string_3);
	}

	internal static Layer ReadLayer(Reader reader)
	{
		string name = DefaultLayer;
		string lineType = string.Empty;
		short color = 7, flags = 0;
		while (!reader.IsStartElement())
		{
			reader.ThrowExceptionIfEOFBeforeExpected();
			string value = reader.NextLineString;
			switch (reader.CurrentLineString)
			{
			case "2": name = value.Trim(); break;
			case "6": lineType = value.Trim(); break;
			case "62": color = short.Parse(value, CultureInfo.InvariantCulture); break;
			case "70": flags = short.Parse(value, CultureInfo.InvariantCulture); break;
			}
			reader.IncreaseCurrentLineNumberBy2();
		}
		var layer = new Layer(name, color, lineType);
		layer.AddReplace(70, flags);
		return layer;
	}
}
