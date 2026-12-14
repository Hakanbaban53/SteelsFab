using SteelsCAM.CadCam;

namespace DXFLibrary;

public class LineType : TableEntry
{
	private short short_0;

	public LineType(string string_2, string string_3, double double_0)
		: base(CommonEnums.eDXFSections.LTYPE.ToString())
	{
		dataAcceptanceList.AddRange(new int[15]
		{
			2, 70, 3, 72, 73, 40, 49, 74, 75, 340,
			46, 50, 44, 45, 9
		});
		AddReplace(2, string_2);
		AddData(70, (short)0);
		AddData(3, string_3);
		AddData(72, (short)65);
		short_0 = 0;
		AddReplace(73, short_0);
		AddReplace(40, double_0);
	}

	public LineType(string string_2)
		: base(string_2, bool_0: true)
	{
	}

	public void AddElement(double double_0)
	{
		AddData(49, double_0);
		short_0++;
		AddReplace(73, short_0);
	}

	public void AddElement(double double_0, string string_2, bool bool_0, double double_1)
	{
		AddData(49, double_0);
		if (bool_0)
		{
			AddData(74, (short)3);
		}
		else
		{
			AddData(74, (short)2);
		}
		AddData(75, (short)0);
		AddData(50, double_1);
		AddData(9, string_2);
		short_0++;
		AddReplace(73, short_0);
	}

	public void AddElement(double double_0, short short_1, bool bool_0, double double_1)
	{
		AddData(49, double_0);
		if (bool_0)
		{
			AddData(74, (short)5);
		}
		else
		{
			AddData(74, (short)4);
		}
		AddData(75, short_1);
		if (double_1 != -1000.0)
		{
			AddData(50, double_1);
		}
		short_0++;
		AddReplace(73, short_0);
	}
}
