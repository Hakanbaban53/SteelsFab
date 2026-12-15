using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using Microsoft.Win32;

namespace SteelsCAM.CadCam;

public class FileManager
{
	[CompilerGenerated]
	private sealed class Class2535
	{
		public string string_0;

		public bool method_0(string string_1)
		{
			return string_1.ToLowerInvariant().Trim() == string_0.ToLowerInvariant().Trim();
		}
	}

	[CompilerGenerated]
	private static Func<CommonEnums.FileExtension, CommonEnums.FileExtension> func_0;

	public static void CheckDirectoryExistsOrCreate(string string_0)
	{
		if (!Directory.Exists(string_0))
		{
			Directory.CreateDirectory(string_0);
		}
	}

	public static FileInfo[] GetFiles(string string_0, string string_1)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(string_0);
		return directoryInfo.GetFiles(string_1);
	}

	public static bool IsDirectoryEmpty(string string_0)
	{
		if (Directory.Exists(string_0))
		{
			return Directory.GetFiles(string_0).Length <= 0;
		}
		return true;
	}

	public static void DeleteDirectory(string string_0)
	{
		try
		{
			if (Directory.Exists(string_0))
			{
				Directory.Delete(string_0, recursive: true);
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	public static void DeleteFile(string string_0)
	{
		try
		{
			if (File.Exists(string_0))
			{
				File.Delete(string_0);
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	public static void DeleteFiles(string string_0)
	{
		try
		{
			if (!Directory.Exists(string_0))
			{
				return;
			}
			FileInfo[] files = GetFiles(string_0, "*.*");
			FileInfo[] array = files;
			foreach (FileInfo fileInfo in array)
			{
				try
				{
					fileInfo.Delete();
				}
				catch
				{
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public static bool MultipleSheetsExist()
	{
		return Directory.GetFiles(ApplicationExtensions.MultiSheetDirectory()).Length > 0;
	}

	public static Dictionary<CommonEnums.FileExtension, string> GetFilters(params CommonEnums.FileExtension[] fileExtension_0)
	{
		if (fileExtension_0 == null)
		{
			return null;
		}
		fileExtension_0.Select((CommonEnums.FileExtension result) => result).ToList();
		Dictionary<CommonEnums.FileExtension, string> dictionary = new Dictionary<CommonEnums.FileExtension, string>();
		foreach (CommonEnums.FileExtension item in fileExtension_0.ToList())
		{
			switch (item)
			{
			case CommonEnums.FileExtension.DXF:
				dictionary.Add(item, string.Format("DXF Files {0} (*{0})", ".DXF"));
				break;
			case CommonEnums.FileExtension.ESSI:
				dictionary.Add(item, string.Format("ESSI Files {0} (*{0})", ".MPG"));
				break;
			case CommonEnums.FileExtension.ESSI_PDF:
				dictionary.Add(item, string.Format("ESSI & PDF Files {0} (*{0})", ".MPG"));
				break;
			case CommonEnums.FileExtension.PDF:
				dictionary.Add(item, string.Format("PDF Files {0} (*{0})", ".PDF"));
				break;
			case CommonEnums.FileExtension.GCODE:
				dictionary.Add(item, string.Format("CAM Files {0} (*{0})", ".CAM"));
				break;
			case CommonEnums.FileExtension.EXCEL:
				dictionary.Add(item, string.Format("Excel Files {0} (*{0})", ".XLSX"));
				break;
			case CommonEnums.FileExtension.CCA:
				dictionary.Add(item, string.Format("Nested Files {0} (*{0})", ".NEST"));
				break;
			case CommonEnums.FileExtension.CAM:
				dictionary.Add(item, string.Format("CAM Files {0} (*{0})", ".CCM"));
				break;
			case CommonEnums.FileExtension.IMAGE:
				dictionary.Add(item, "IMAGE Files (*.jpg|*.gif|*.png|*.bmp))");
				break;
			case CommonEnums.FileExtension.PIPE:
				dictionary.Add(item, string.Format("Pipe Files {0} (*{0})", ".PIPE"));
				break;
			case CommonEnums.FileExtension.NC:
				dictionary.Add(item, string.Format("NC Files {0} (*{0})", ".NC"));
				break;
			case CommonEnums.FileExtension.LXD:
				dictionary.Add(item, string.Format("LXD Files {0} (*{0})", ".LXD"));
				break;
			}
		}
		return dictionary;
	}

	public static string GetFileExtension(CommonEnums.FileExtension fileExtension_0)
	{
		return fileExtension_0 switch
		{
			CommonEnums.FileExtension.DXF => ".DXF", 
			CommonEnums.FileExtension.ESSI => ".MPG", 
			CommonEnums.FileExtension.ESSI_PDF => ".MPG", 
			CommonEnums.FileExtension.PDF => ".PDF", 
			CommonEnums.FileExtension.GCODE => ".CAM", 
			CommonEnums.FileExtension.EXCEL => ".XLSX", 
			CommonEnums.FileExtension.CCA => ".NEST", 
			CommonEnums.FileExtension.CAM => ".CCM", 
			CommonEnums.FileExtension.IMAGE => ".jpg|*.gif|*.png|*.bmp", 
			CommonEnums.FileExtension.PIPE => ".PIPE", 
			CommonEnums.FileExtension.NC => ".NC", 
			CommonEnums.FileExtension.LXD => ".LXD", 
			_ => string.Empty, 
		};
	}

	public static string GetFileExtension(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return string.Empty;
		}
		int num = string_0.LastIndexOf('.');
		if (num < 0)
		{
			return string.Empty;
		}
		return string_0.Substring(num);
	}

	public static string GetFileNameWithoutExtension(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return string.Empty;
		}
		List<string> list = string_0.Split('\\').ToList();
		if (list != null && list.Count != 0)
		{
			return smethod_0(list.LastOrDefault());
		}
		return smethod_0(string_0);
	}

	private static string smethod_0(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return string_0;
		}
		string string_1 = GetFileExtension(string_0);
		if (string.IsNullOrEmpty(string_1))
		{
			return string_0;
		}
		List<string> allExtensions = CommonConstants.FileExtension.GetAllExtensions();
		if (allExtensions != null && allExtensions.Count != 0)
		{
			if (allExtensions.Any((string text) => text.ToLowerInvariant().Trim() == string_1.ToLowerInvariant().Trim()))
			{
				return Path.GetFileNameWithoutExtension(string_0);
			}
			return string_0;
		}
		return string_0;
	}

	internal static string[] GetFilesPathSorted(string rootDirectory, string[] searchPatterns, SearchOption searchOption = SearchOption.TopDirectoryOnly)
	{
		try
		{
			List<string> list = new List<string>();
			List<DateTime> creationDates = new List<DateTime>();
			foreach (string searchPattern in searchPatterns)
			{
				string[] files = Directory.GetFiles(rootDirectory, searchPattern, searchOption);
				list.AddRange(files);
				Array.ForEach(files, (string file) =>
				{
					creationDates.Add(new FileInfo(file).LastAccessTime);
				});
			}
			string[] array = list.ToArray();
			Array.Sort(creationDates.ToArray(), array);
			return array.Reverse().ToArray();
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
			return new string[0];
		}
	}

	public static string GetSearchPattern(CommonEnums.FileExtension fileExtension_0)
	{
		string fileExtension = GetFileExtension(fileExtension_0);
		return $"*{fileExtension}";
	}

	public static string SelectWindowsFile(params CommonEnums.FileExtension[] types) =>
		SelectWindowsFile(ApplicationExtensions.BaseOwner, types);

	internal static string SelectWindowsFile(Window owner, params CommonEnums.FileExtension[] types)
	{
		var configuration = Configuration.GetConfiguration();
		var dialog = CreateWindowsOpenDialog(configuration.OpenFileDialogFolderPath, types);
		if (!ShowWindowsDialog(dialog, owner))
		{
			return null;
		}

		if (!HasSupportedExtension(dialog.FileName, types))
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("INVALID_OPERATION"));
			return null;
		}

		configuration.OpenFileDialogFolderPath = Path.GetDirectoryName(dialog.FileName);
		Configuration.Save(configuration);
		Configuration.ReadAndUpdateLastJobConfig();
		return dialog.FileName;
	}

	public static string[] SelectWindowsFiles(Window owner, string initialDirectory, params CommonEnums.FileExtension[] types)
	{
		var dialog = CreateWindowsOpenDialog(initialDirectory, types, multiselect: true);
		if (!ShowWindowsDialog(dialog, owner))
		{
			return Array.Empty<string>();
		}
		var files = dialog.FileNames;
		if (files.All(file => HasSupportedExtension(file, types)))
		{
			return files;
		}
		Common.ShowMessage(CommonFunction.GetUIMessage("INVALID_OPERATION"));
		return Array.Empty<string>();
	}

	public static string SelectWindowsSaveFile(string initialDirectory, string fileName, params CommonEnums.FileExtension[] types)
	{
		var dialog = CreateWindowsSaveDialog(initialDirectory, fileName, types);
		if (!ShowWindowsDialog(dialog, ApplicationExtensions.BaseOwner))
		{
			return null;
		}
		if (!HasSupportedExtension(dialog.FileName, types))
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("INVALID_OPERATION"));
			return null;
		}
		return dialog.FileName;
	}

	internal static bool HasSupportedExtension(string path, CommonEnums.FileExtension[] types)
	{
		string extension = Path.GetExtension(path);
		return types.Any(type => GetSearchPattern(type).Split('|')
			.Any(pattern => string.Equals(pattern.TrimStart('*'), extension, StringComparison.OrdinalIgnoreCase)));
	}

	private static OpenFileDialog CreateWindowsOpenDialog(string initialDirectory, CommonEnums.FileExtension[] types, bool multiselect = false) => new()
	{
		Filter = GetWindowsDialogFilter(types, includeCombined: true),
		InitialDirectory = initialDirectory ?? string.Empty,
		CheckFileExists = true,
		CheckPathExists = true,
		Multiselect = multiselect
	};

	private static SaveFileDialog CreateWindowsSaveDialog(string initialDirectory, string fileName, CommonEnums.FileExtension[] types) => new()
	{
		Filter = GetWindowsDialogFilter(types),
		InitialDirectory = initialDirectory ?? string.Empty,
		FileName = fileName ?? string.Empty,
		DefaultExt = GetFileExtension(types[0]),
		CheckPathExists = true,
		OverwritePrompt = true
	};

	private static string GetWindowsDialogFilter(CommonEnums.FileExtension[] types, bool includeCombined = false)
	{
		string filter = string.Join("|", GetFilters(types).Select(option =>
			option.Value.Replace('|', ';') + "|" + GetSearchPattern(option.Key).Replace('|', ';')));
		if (!includeCombined || types.Length < 2)
		{
			return filter;
		}

		string label = SteelsCAM.Localization.LocalizedText.Get("FileDialog.SupportedFiles");
		string patterns = string.Join(";", types.Select(type => GetSearchPattern(type).Replace('|', ';')));
		return label + "|" + patterns + "|" + filter;
	}

	private static bool ShowWindowsDialog(FileDialog dialog, Window owner) =>
		(owner?.IsVisible == true ? dialog.ShowDialog(owner) : dialog.ShowDialog()) == true;

	public static string GetFileNameSuggestion(CommonEnums.FileExtension fileExtension_0)
	{
		if (fileExtension_0 != CommonEnums.FileExtension.ESSI_PDF && fileExtension_0 != CommonEnums.FileExtension.ESSI && fileExtension_0 != CommonEnums.FileExtension.PDF && fileExtension_0 != CommonEnums.FileExtension.NC)
		{
			return string.Empty;
		}
		return GetFileNameSuggestion(Configuration.GetConfiguration(), fileExtension_0);
	}

	public static string GetFileNameSuggestion(Configuration configuration_0, CommonEnums.FileExtension fileExtension_0)
	{
		if (fileExtension_0 != CommonEnums.FileExtension.ESSI_PDF && fileExtension_0 != CommonEnums.FileExtension.ESSI && fileExtension_0 != CommonEnums.FileExtension.PDF && fileExtension_0 != CommonEnums.FileExtension.NC)
		{
			return string.Empty;
		}
		return smethod_1(configuration_0.PdfExportSettings.FileNamePrefix, configuration_0.PdfExportSettings.FileCounter);
	}

	private static string smethod_1(string string_0, int int_0)
	{
		return $"{string_0.Trim()}{int_0 + 1}".Trim();
	}

	[CompilerGenerated]
	private static CommonEnums.FileExtension smethod_2(CommonEnums.FileExtension fileExtension_0)
	{
		return fileExtension_0;
	}
}
