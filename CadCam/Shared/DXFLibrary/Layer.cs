using SteelsCAM.CadCam;

namespace DXFLibrary;

public class Layer : TableEntry
{
	public const string DefaultLayer = "0";

	public Layer(string string_2, short short_0, string string_3)
		: base(CommonEnums.eDXFSections.LAYER.ToString())
	{
		dataAcceptanceList.AddRange(new int[7] { 2, 70, 62, 6, 290, 370, 390 });
		AddReplace(70, (short)0);
		AddReplace(2, string_2);
		AddReplace(62, short_0);
		AddReplace(6, string_3);
	}
}
