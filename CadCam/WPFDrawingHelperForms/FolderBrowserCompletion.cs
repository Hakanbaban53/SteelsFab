using System;
using System.IO;
using System.Linq;
using System.Windows.Controls;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcDesktopFolderBrowser
{
	private void FolderPath_Populating(object sender, PopulatingEventArgs e)
	{
		txtPathInfo.ItemsSource = FindSuggestedDirectories(e.Parameter);
	}

	private static string[] FindSuggestedDirectories(string text)
	{
		int separator = text.LastIndexOf('\\');
		if (separator < 2 || text[1] != ':')
		{
			return Array.Empty<string>();
		}

		string directory = text.Substring(0, separator + 1);
		string prefix = text.Substring(separator + 1);
		try
		{
			return new DirectoryInfo(directory).EnumerateDirectories()
				.Where(folder => !folder.Name.StartsWith(".", StringComparison.Ordinal)
					&& folder.Name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
					&& (folder.Attributes & FileAttributes.Hidden) == 0)
				.Select(folder => directory + folder.Name)
				.ToArray();
		}
		catch (Exception error) when (error is IOException || error is UnauthorizedAccessException
			|| error is ArgumentException || error is NotSupportedException)
		{
			return Array.Empty<string>();
		}
	}
}
