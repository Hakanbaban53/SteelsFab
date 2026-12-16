using System.Collections.Generic;
using System.IO;
using System.Linq;
using SteelsCAM.Data;

namespace SteelsCAM.CadCam.Logging;

public class LogGrabber
{
	public string[] GetLogFiles()
	{
		return smethod_0().ToArray();
	}

	private static string[] smethod_0()
	{
		string path = ApplicationPaths.CreateLogsDirectory();
		if (!Directory.Exists(path))
		{
			return new string[0];
		}
		List<string> source = Directory.GetFiles(path, "*.*", SearchOption.AllDirectories).ToList();
		return (from fileInfo_0 in (from string_0 in source
				select new FileInfo(string_0) into fileInfo_0
				orderby fileInfo_0.CreationTime descending
				select fileInfo_0).Take(20)
			select fileInfo_0.FullName).ToArray();
	}

}
