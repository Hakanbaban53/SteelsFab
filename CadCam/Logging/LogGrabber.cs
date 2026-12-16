using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.Data;

namespace SteelsCAM.CadCam.Logging;

public class LogGrabber
{
	private const int int_0 = 20;

	[CompilerGenerated]
	private static Func<string, FileInfo> func_0;

	[CompilerGenerated]
	private static Func<FileInfo, DateTime> func_1;

	[CompilerGenerated]
	private static Func<FileInfo, string> func_2;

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
