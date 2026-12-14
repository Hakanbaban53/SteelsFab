using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Compat;
using Microsoft.Win32;

namespace SteelsCAM.CadCam.Logging;

public static class ReportErrorHelper
{
	[CompilerGenerated]
	private static Func<NestingShape, string> func_0;

	[CompilerGenerated]
	private static Func<string, bool> func_1;

	[CompilerGenerated]
	private static Action<string> action_0;

	public static void ReportError(string string_0)
	{
		Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog();
		saveFileDialog.DefaultExt = ".zip";
		saveFileDialog.FileName = string.Format("SteelsCAM_ErrorReport_{0}.zip", DateTime.Now.ToString("ddMMyyy_HHmmss"));
		saveFileDialog.Filter = "Zip Archive (*.zip)|*.zip";
		Microsoft.Win32.SaveFileDialog saveFileDialog2 = saveFileDialog;
		if (saveFileDialog2.ShowDialog() ?? false)
		{
			try
			{
				smethod_0(saveFileDialog2.FileName, string_0);
				Common.ShowMessage(CommonFunction.GetUIMessage("ERROR_REPORT_GENERATED"), CommonFunction.GetUIMessage("ERROR_REPORT"));
			}
			catch (Exception exception_)
			{
				ExceptionHelper.LogError(exception_);
				Common.ShowMessage(CommonFunction.GetUIMessage("ERROR_REPORT_GENERATION_FAILED"), CommonFunction.GetUIMessage("ERROR_REPORT"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}
	}

	private static void smethod_0(string string_0, string string_1)
	{
		List<string> list = new List<string>();
		using ZipFile zipFile = new ZipFile();
		string[] logFiles = new LogGrabber().GetLogFiles();
		if (logFiles.Length > 0)
		{
			zipFile.AddFiles(logFiles, "Logs");
		}
		string text = smethod_1(Path.GetFileName(Configuration.ConfigurationFileName));
		if (SerializationHelper.ProtoSerialize(Configuration.GetConfiguration(), text))
		{
			zipFile.AddFile(text, "");
			list.Add(text);
		}
		List<NestingShape> lastNestingShapes = Configuration.GetConfiguration().LastNestingShapes;
		text = smethod_1("LastNestingShapes_Config.xml");
		if (SerializationHelper.XmlSerialize(lastNestingShapes, text))
		{
			zipFile.AddFile(text, "");
			list.Add(text);
		}
		if (lastNestingShapes != null && lastNestingShapes.Count > 0)
		{
			foreach (string item in from nestingShape_0 in lastNestingShapes
				select nestingShape_0.ShapeFilePath into path
				where File.Exists(path)
				select path)
			{
				try
				{
					FileStream fileStream = File.OpenRead(item);
					fileStream.Close();
					zipFile.AddFile(item, "LastNestingShapes");
				}
				catch (Exception)
				{
				}
			}
		}
		Assembly assembly = Assembly.GetExecutingAssembly() ?? Assembly.GetEntryAssembly() ?? Assembly.GetCallingAssembly();
		string text2 = $"Version : {assembly.GetName().Version} {Environment.NewLine}Error Description: {Environment.NewLine}";
		text2 += string_1;
		zipFile.AddEntry("Note.txt", text2);
		zipFile.Save(string_0);
		try
		{
			list.ForEach((string path) =>
			{
				File.Delete(path);
			});
		}
		catch (Exception)
		{
		}
	}

	private static string smethod_1(string string_0)
	{
		string text = Path.GetTempPath() + string_0;
		if (File.Exists(text))
		{
			File.Delete(text);
		}
		return text;
	}

	[CompilerGenerated]
	private static string smethod_2(NestingShape nestingShape_0)
	{
		return nestingShape_0.ShapeFilePath;
	}

	[CompilerGenerated]
	private static bool smethod_3(string string_0)
	{
		return File.Exists(string_0);
	}

	[CompilerGenerated]
	private static void smethod_4(string string_0)
	{
		File.Delete(string_0);
	}
}
