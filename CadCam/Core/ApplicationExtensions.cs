using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using SteelsCAM.Data;

namespace SteelsCAM.CadCam;

public static class ApplicationExtensions
{
	private static int int_0 = 1000;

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

	public static string SheetStockHoldingDirectory()
	{
		Configuration configuration = Configuration.GetConfiguration();
		return configuration.SheetStockHoldingDirectoryPath;
	}

	public static string NewUsedStockSheetFileName()
	{
		string text = Path.Combine(ApplicationPaths.UsedStockSheetsDirectory, DateTime.Now.Ticks + ".DXF");
		File.Create(text).Close();
		return text;
	}

	public static string GetUniqueGroupPartFileName()
	{
		return Path.Combine(ApplicationPaths.GroupPartsDirectory, GetNextBaseIndex() + ".CCA");
	}

	public static string GetUniqueTmpGroupPartFileName(string string_6)
	{
		return Path.Combine(ApplicationPaths.GroupPartsDirectory, GetNextBaseIndex() + string_6);
	}

	public static string GetUniqueTmpStandardPartFileName()
	{
		return Path.Combine(ApplicationPaths.TempStandardPartsDirectory, GetNextBaseIndex() + ".CCA");
	}

	public static string GetUniqueTmpStandardPartFileNameWithPrefix(string string_6)
	{
		return Path.Combine(ApplicationPaths.TempStandardPartsDirectory, $"{string_6}-{GetNextBaseIndex()}.CCA");
	}

	public static string GetUniqueTmpStandardPartFileName(string string_6)
	{
		return Path.Combine(ApplicationPaths.TempStandardPartsDirectory, GetNextBaseIndex() + string_6);
	}

	public static string GetNestedJobsFileName()
	{
		string path = ApplicationPaths.NestedJobsDirectory;
		string path2 = string.Format("JOB-{0}.CCN", DateTime.Now.ToString("yy-MM-dd-hh-mm-ss"));
		return Path.Combine(path, path2);
	}

	public static string GetSimulationFileName()
	{
		return Path.Combine(ApplicationPaths.SimulationDirectory, $"Simulation-{Utils.GetCurrentTimeStamp()}-{Guid.NewGuid():N}.CCA");
	}

	internal static bool IsTemporarySimulationJob(string path)
	{
		if (string.IsNullOrEmpty(path) || !Path.IsPathFullyQualified(path))
			return false;
		string name = Path.GetFileNameWithoutExtension(path);
		if (!name.StartsWith("Simulation-", StringComparison.Ordinal)
			|| !Guid.TryParseExact(name[(name.LastIndexOf('-') + 1)..], "N", out _)
			|| !Path.GetExtension(path).Equals(".CCA", StringComparison.OrdinalIgnoreCase))
			return false;
		return string.Equals(Path.GetDirectoryName(Path.GetFullPath(path)), ApplicationPaths.SimulationDirectory,
			OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
	}

	internal static void DeleteTemporarySimulationJob(string path)
	{
		try
		{
			if (IsTemporarySimulationJob(path))
				File.Delete(path);
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
		{
			ExceptionHelper.LogError(ex);
		}
	}

	public static string GetNestedJobsFileName(string string_6)
	{
		string path = string.Format("JOB-{0}.CCN", DateTime.Now.ToString("yy-MM-dd-hh-mm-ss"));
		return Path.Combine(string_6, path);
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
		return Path.Combine(ApplicationPaths.TempPreviewImagesDirectory, $"Part-{GetNextBaseIndex()}.png");
	}

	public static Uri GetPartPreviewNotAvailableURI()
	{
		return new Uri(ApplicationPaths.MissingPartPreview, UriKind.Absolute);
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

	public static void DeleteInstanceBaseDirectory()
	{
		var retained = new HashSet<string>(OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
		var shapes = Configuration.GetConfiguration().LastNestingShapes;
		if (shapes != null)
		{
			try
			{
				foreach (var shape in shapes)
				{
					string instance = ApplicationPaths.InstanceNameForTemporaryFile(shape.ShapeFilePath);
					if (instance != null)
						retained.Add(instance);
				}
			}
			catch (Exception exception)
			{
				ExceptionHelper.LogError(exception);
			}
		}
		ApplicationPaths.DeleteUnusedInstanceDirectories(retained);
	}

	public static List<string> ToList(this StringBuilder stringBuilder_0)
	{
		return stringBuilder_0.ToString().Split(new string[1] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries).ToList();
	}
}
