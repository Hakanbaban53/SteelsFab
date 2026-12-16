using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using SteelsCAM.Data;

namespace SteelsCAM.CadCam;

public class ExceptionHelper
{
	public static void LogError(string string_0, Exception exception_0, bool bool_0 = false)
	{
		Exception exception_1 = new Exception(string_0, exception_0);
		LogError(exception_1, bool_0);
	}

	public static void LogError(Exception exception_0, bool bool_0)
	{
		if (bool_0)
		{
			smethod_1(exception_0);
		}
		else
		{
			LogError(exception_0);
		}
	}

	public static void LogError(Exception exception_0)
	{
		try
		{
			string text = ApplicationPaths.CreateLogsDirectory();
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

	public static void LogError(string string_0, string string_1)
	{
		try
		{
			string text = ApplicationPaths.CreateLogsDirectory();
			string text2 = DateTime.Now.ToString("yyyy-MM-dd-hh-mm-ss-tt-fffff");
			string text3 = Path.Combine(text, string_1 + text2);
			if (File.Exists(text3))
			{
				text3 += DateTime.Now.ToString("fffff");
			}
			using FileStream stream = new FileStream(text3, FileMode.Create, FileAccess.Write, FileShare.Read);
			using StreamWriter streamWriter = new StreamWriter(stream);
			streamWriter.Write(string_0);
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
		stringBuilder.AppendLine(exception_0.ToString());
		stringBuilder.AppendLine("------------StackTrace-----------");
		stringBuilder.AppendLine(exception_0.StackTrace);
		while (exception_0.InnerException != null)
		{
			exception_0 = exception_0.InnerException;
			stringBuilder.AppendLine();
			stringBuilder.AppendLine();
			stringBuilder.AppendLine(exception_0.ToString());
			stringBuilder.AppendLine("------------Inner Exception StackTrace-----------");
			stringBuilder.AppendLine(exception_0.StackTrace);
		}
		stringBuilder.AppendLine();
		stringBuilder.AppendLine($"{RuntimeInformation.OSDescription} - {RuntimeInformation.OSArchitecture}");
		stringBuilder.AppendLine("---------------------------------------------------------------------------------");
		stringBuilder.AppendLine(RuntimeInformation.FrameworkDescription);
		stringBuilder.AppendLine("---------------------------------------------------------------------------------");
		return stringBuilder.ToString();
	}

	private static void smethod_1(Exception exception_0)
	{
		string string_ = smethod_0(exception_0);
		LogErrorWithCreateFileByDate(string_, bool_0: true);
	}

	public static void LogErrorWithCreateFileByDate(string string_0, bool bool_0 = false)
	{
		string text = ApplicationPaths.CreateLogsDirectory();
		try
		{
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			string path = DateTime.Now.ToString("yyyy-MM-dd");
			string path2 = Path.Combine(text, path);
			using FileStream stream = new FileStream(path2, FileMode.Append, FileAccess.Write, FileShare.Read);
			using StreamWriter streamWriter = new StreamWriter(stream);
			streamWriter.WriteLine(string_0);
			streamWriter.Flush();
			streamWriter.Close();
		}
		catch
		{
			if (Debugger.IsAttached)
			{
				Debugger.Break();
			}
		}
		finally
		{
			if (bool_0 && Debugger.IsAttached)
			{
				Debugger.Break();
			}
		}
	}
}
