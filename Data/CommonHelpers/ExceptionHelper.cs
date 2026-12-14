using System;
using System.IO;
using System.Reflection;
using System.Text;

using SteelsCAM.Data.Storage;

namespace CommonHelpers;

public class ExceptionHelper
{
	public static void LogError(Exception exception_0)
	{
		string text = smethod_1();
		try
		{
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			string path = DateTime.Now.ToString("yyyy-MM-dd-hh-mm-ss-tt-fffff");
			string text2 = Path.Combine(text, path);
			if (File.Exists(text2))
			{
				text2 += DateTime.Now.ToString("fffff");
			}
			using FileStream stream = new FileStream(text2, FileMode.Create, FileAccess.Write, FileShare.Read);
			using StreamWriter streamWriter = new StreamWriter(stream);
			string value = smethod_0(exception_0);
			streamWriter.Write(value);
			streamWriter.Flush();
			streamWriter.Close();
		}
		catch
		{
		}
	}

	private static string smethod_0(Exception exception_0)
	{
		Assembly assembly = Assembly.GetExecutingAssembly() ?? Assembly.GetEntryAssembly() ?? Assembly.GetCallingAssembly();
		string value = $"Version : {assembly.GetName().Version} {Environment.NewLine}";
		StringBuilder stringBuilder = new StringBuilder(value);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine();
		stringBuilder.AppendLine(exception_0.ToString());
		stringBuilder.AppendLine();
		stringBuilder.AppendLine(exception_0.StackTrace);
		while (exception_0.InnerException != null)
		{
			exception_0 = exception_0.InnerException;
			stringBuilder.AppendLine();
			stringBuilder.AppendLine();
			stringBuilder.AppendLine(exception_0.ToString());
		}
		return stringBuilder.ToString();
	}

	private static string smethod_1()
	{
		return Path.Combine(UserSettingsPaths.ProfileRoot, "Temp", "Logs");
	}
}
