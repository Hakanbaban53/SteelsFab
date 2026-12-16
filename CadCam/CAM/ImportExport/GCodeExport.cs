using System.Collections.Generic;
using System.IO;

namespace SteelsCAM.CadCam;

public class GCodeExport
{
	public static void ExportToGCode(List<IDrawObject> list_0, string string_0)
	{
		Stream stream = new FileStream(string_0, FileMode.Create);
		if (File.Exists(string_0))
		{
			StreamWriter streamWriter = new StreamWriter(stream);
			streamWriter.Write("% \n");
			streamWriter.Write("G21 \n");
			streamWriter.Write("G90 \n");
			streamWriter.Write("G41 \n");
			streamWriter.Write("M03 \n");
			streamWriter.Write("G45 \n");
			foreach (IDrawObject item in list_0)
			{
				item.GetGCodeEntity(streamWriter);
			}
			streamWriter.Write("M05 \n");
			streamWriter.Write("M30");
			streamWriter.Close();
		}
		stream.Close();
	}
}
