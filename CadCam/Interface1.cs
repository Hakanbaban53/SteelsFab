using System.Collections.Generic;
using SteelsCAM.CadCam;

internal interface Interface1
{
	List<IDrawObject> imethod_0(string string_0);

	List<IDrawObject> imethod_1(string[] string_0);

	bool Save(List<IDrawObject> list_0, string string_0);
}
