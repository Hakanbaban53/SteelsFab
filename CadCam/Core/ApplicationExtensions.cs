using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Forms;
using SteelsCAM.Data.Storage;

using SteelsCAM.Data;

namespace SteelsCAM.CadCam;

public static class ApplicationExtensions
{
	private const string string_0 = "reportlogo.bmp";

	private static string string_1 = string.Empty;

	private static string string_2 = string.Empty;

	private static int int_0 = 1000;

	private static readonly Lazy<string> userDataDirectory = new Lazy<string>(() =>
		Directory.CreateDirectory(UserSettingsPaths.ProfileRoot).FullName);

	private static readonly string string_4 = Path.Combine(UserSettingsPaths.ProfileRoot, "BaseRoot");

	private static string string_5 = string.Empty;

	[CompilerGenerated]
	private static Avalonia.Controls.Window window_0;

	public static Avalonia.Controls.Window BaseOwner
	{
		[CompilerGenerated]
		get
		{
			return window_0;
		}
		[CompilerGenerated]
		set
		{
			window_0 = value;
		}
	}

	public static string PdfReportLogoBase()
	{
		return Path.Combine(AppContext.BaseDirectory, "Images", string_0);
	}

	public static string PdfReportData()
	{
		return CreatePath("PdfReportData", bool_0: false);
	}

	public static string PdfReportLogo() => PdfReportLogoBase();

	public static string SheetStockHoldingFilePath()
	{
		return Path.Combine(DataDirectory(), "StockManagment.xml");
	}

	public static string SheetStockHoldingDirectory()
	{
		Configuration configuration = Configuration.GetConfiguration();
		return configuration.SheetStockHoldingDirectoryPath;
	}

	public static string UsedStockSheetDirectory()
	{
		return CreatePath(Path.Combine(DataDirectory(), "UsedStockSheets"), bool_0: false);
	}

	public static string NewUsedStockSheetFileName()
	{
		string text = Path.Combine(UsedStockSheetDirectory(), DateTime.Now.Ticks + ".DXF");
		File.Create(text).Close();
		return text;
	}

	public static string DataDirectory()
	{
		return CreatePath("Data", bool_0: false);
	}

	public static string MyGalleryDirectory()
	{
		string legacy = Path.Combine(AppContext.BaseDirectory, "MyGallery");
		return Directory.Exists(legacy) ? legacy : Path.Combine(UserSettingsPaths.ProfileRoot, "MyGallery");
	}

	public static string ConsumableCostFilePath()
	{
		return UserSettingsPaths.LegacyConsumableCosts;
	}

	public static string MultiSheetDirectory()
	{
		if (string.IsNullOrEmpty(string_1))
		{
			string_1 = CreatePath("MultiSheet");
		}
		return string_1;
	}

	public static string TempGroupDirectory()
	{
		return CreatePath("Temp\\Group");
	}

	public static string TempLogsDirectory()
	{
		return CreatePath("Temp\\Logs", bool_0: false);
	}

	public static string GetTempSheetStocksDirectoryPath(string string_6)
	{
		return CreatePath($"Temp\\{string_6}", bool_0: false);
	}

	public static string GroupPartsDirectory()
	{
		if (string.IsNullOrEmpty(string_2))
		{
			string_2 = CreatePath("Temp\\GroupParts\\");
		}
		return string_2;
	}

	public static string GetUniqueGroupPartFileName()
	{
		return GroupPartsDirectory() + "\\" + GetNextBaseIndex() + ".CCA";
	}

	public static string GetUniqueTmpGroupPartFileName(string string_6)
	{
		return GroupPartsDirectory() + "\\" + GetNextBaseIndex() + string_6;
	}

	public static string GetStandardPartDirectory()
	{
		return Path.Combine(AppContext.BaseDirectory, "StandardParts");
	}

	public static string GetTmpStandardPartDirectory()
	{
		return CreatePath("Temp\\StandardPart");
	}

	public static string GetUniqueTmpStandardPartFileName()
	{
		return GetTmpStandardPartDirectory() + "\\" + GetNextBaseIndex() + ".CCA";
	}

	public static string GetUniqueTmpStandardPartFileNameWithPrefix(string string_6)
	{
		return string.Concat(GetTmpStandardPartDirectory(), "\\", string_6 + "-" + GetNextBaseIndex(), ".CCA");
	}

	public static string GetUniqueTmpStandardPartFileName(string string_6)
	{
		return GetTmpStandardPartDirectory() + "\\" + GetNextBaseIndex() + string_6;
	}

	public static string GetStandardImageDir()
	{
		return GetStandardPartDirectory() + "\\ImageStandardPart";
	}

	public static string GetNestedJobsFileName()
	{
		string path = NestedJobsDirectory();
		string path2 = string.Format("JOB-{0}.CCN", DateTime.Now.ToString("yy-MM-dd-hh-mm-ss"));
		return Path.Combine(path, path2);
	}

	public static string GetSimulationFileName()
	{
		string path = SimulationDirectory();
		string path2 = string.Format("Simulation-{0}{1}", Utils.GetCurrentTimeStamp(), ".CCA");
		return Path.Combine(path, path2);
	}

	public static string NestedJobsDirectory()
	{
		return CreatePath("Temp\\NestedJobs", bool_0: false);
	}

	public static string NestedJobsDirectory(string string_6)
	{
		try
		{
			if (!Directory.Exists(string_6))
			{
				Directory.CreateDirectory(string_6);
			}
		}
		catch (Exception)
		{
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
			Directory.CreateDirectory(folderPath);
			string_6 = folderPath;
		}
		return string_6;
	}

	private static void smethod_0(string string_6)
	{
		string string_7 = string_6 + "\\PDF";
		smethod_1(string_7);
		string string_8 = string_6 + "\\DXF";
		smethod_1(string_8);
		string string_9 = string_6 + "\\MPG";
		smethod_1(string_9);
	}

	private static void smethod_1(string string_6)
	{
		if (!Directory.Exists(string_6))
		{
			Directory.CreateDirectory(string_6);
		}
	}

	public static string GetNestedJobsFileName(string string_6)
	{
		string path = string.Format("JOB-{0}.CCN", DateTime.Now.ToString("yy-MM-dd-hh-mm-ss"));
		return Path.Combine(string_6, path);
	}

	public static string SimulationDirectory()
	{
		return CreatePath("Temp\\Simulation");
	}

	public static string TempPreviewImagesDirectory()
	{
		return CreatePath("Temp\\PartPreviewImages");
	}

	public static int GetNextBaseIndex()
	{
		int_0++;
		return int_0;
	}

	public static void SetBaseIndex(int int_1)
	{
		int_0 = int_1;
	}

	public static string GetPartPreviewFileName()
	{
		return string.Format(CreatePath("Temp\\PartPreviewImages\\Part-{0}.png"), GetNextBaseIndex());
	}

	public static Uri GetPartPreviewNotAvailableURI()
	{
		return new Uri(GetPartPreviewNotAvailableFileName(), UriKind.Absolute);
	}

	public static string GetPartPreviewNotAvailableFileName()
	{
		return Path.GetDirectoryName(Assembly.GetEntryAssembly().Location) + "\\Images\\nopreview.jpeg";
	}

	public static string PDfFont() => Path.Combine(AppContext.BaseDirectory, "Fonts", "Arial.ttf");

	public static string CreatePath(string string_6, bool bool_0 = true)
	{
		string text;
		if (!bool_0)
		{
			text = Path.Combine(GetLocalAppDataPath(), string_6);
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			return text;
		}
		if (!Directory.Exists(string_5))
		{
			CreateInstanceBaseAppDataDirectory();
		}
		text = Path.Combine(string_5, string_6);
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text;
	}

	public static void AddToDictionaryToIncrease<T>(this Dictionary<T, int> dictionary_0, T gparam_0, int int_1)
	{
		if (dictionary_0.ContainsKey(gparam_0))
		{
			dictionary_0[gparam_0] += int_1;
		}
		else
		{
			dictionary_0.Add(gparam_0, int_1);
		}
	}

	public static string GetLocalAppDataPath() => userDataDirectory.Value;

	private static void smethod_2()
	{
		string localAppDataPath = GetLocalAppDataPath();
		string path = Path.Combine(localAppDataPath, "BaseRoot");
		if (!Directory.Exists(path))
		{
			Directory.CreateDirectory(path);
		}
	}

	public static void ClearBaseRootDirectory()
	{
		if (Process.GetProcessesByName(Path.GetFileNameWithoutExtension(Assembly.GetEntryAssembly().Location)).Length == 0 && Directory.Exists(string_4))
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(string_4);
			directoryInfo.Delete(recursive: true);
		}
	}

	public static void CreateInstanceBaseAppDataDirectory()
	{
		if (!Directory.Exists(string_4))
		{
			smethod_2();
		}
		string path = string_4;
		string path2 = Path.Combine(path, ProductIdentity.Name + Guid.NewGuid().ToString());
		while (Directory.Exists(path2))
		{
			path2 = Path.Combine(path, Guid.NewGuid().ToString());
		}
		Directory.CreateDirectory(path2);
		string_5 = path2;
	}

	public static void DeleteInstanceBaseDirectory()
	{
		Configuration configuration = Configuration.GetConfiguration();
		List<string> list = new List<string>();
		if (!configuration.LastNestingShapes.IsNullOrEmpty())
		{
			try
			{
				for (int i = 0; i < configuration.LastNestingShapes.Count; i++)
				{
					string shapeFilePath = configuration.LastNestingShapes[i].ShapeFilePath;
					int num = shapeFilePath.LastIndexOf("Temp");
					if (num < 0)
					{
						continue;
					}
					string text = shapeFilePath.Substring(0, num - 1);
					if (!string.IsNullOrEmpty(text))
					{
						string text2 = text.Substring(text.LastIndexOf("\\") + 1);
						if (!string.IsNullOrEmpty(text2) && !list.Contains(text2))
						{
							list.Add(text2);
						}
					}
				}
			}
			catch (Exception exception_)
			{
				ExceptionHelper.LogError(exception_);
			}
		}
		if (!string.IsNullOrEmpty(string_5) && Directory.Exists(string_5))
		{
			smethod_3(list);
		}
	}

	public static string GetExcludeDirectories(string string_6)
	{
		string text = string_5.Substring(string_5.LastIndexOf("\\") + 1);
		DirectoryInfo directoryInfo = new DirectoryInfo(string_6);
		if (directoryInfo != null && directoryInfo.Parent != null)
		{
			string fullName = directoryInfo.Parent.FullName;
			string text2 = fullName.Substring(fullName.LastIndexOf("\\") + 1);
			while (text != text2)
			{
				text2 = GetExcludeDirectories(fullName);
				if (string.IsNullOrEmpty(text2))
				{
					break;
				}
			}
			return text2;
		}
		return string.Empty;
	}

	private static void smethod_3(List<string> list_0)
	{
		string oldValue = string_5.Substring(string_5.LastIndexOf("\\") + 1);
		string path = string_5.Replace(oldValue, string.Empty).Trim();
		string[] directories = Directory.GetDirectories(path);
		string[] array = directories;
		foreach (string text in array)
		{
			if (!Directory.Exists(text))
			{
				continue;
			}
			string instanceName = Path.GetFileName(text);
			if (list_0.Contains(instanceName))
			{
				continue;
			}
			try
			{
				if (Mutex.TryOpenExisting(instanceName, out Mutex mutex))
				{
					mutex.Dispose();
				}
				else
				{
					try
					{
						Directory.Delete(text, recursive: true);
					}
					catch
					{
					}
				}
			}
			catch (Exception exception_)
			{
				ExceptionHelper.LogError(exception_);
			}
		}
	}

	public static string GetInstanceBaseDirectoryPath()
	{
		if (!Directory.Exists(string_5))
		{
			CreateInstanceBaseAppDataDirectory();
		}
		return string_5;
	}

	public static string GetInstanceBaseDirectoryNameOnly()
	{
		return new DirectoryInfo(GetInstanceBaseDirectoryPath()).Name;
	}

	public static List<string> ToList(this StringBuilder stringBuilder_0)
	{
		return stringBuilder_0.ToString().Split(new string[1] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries).ToList();
	}
}
