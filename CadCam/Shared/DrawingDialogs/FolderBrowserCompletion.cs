using System;
using System.IO;
using System.Linq;
using Avalonia.Controls;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcDesktopFolderBrowser
    {
        private void FolderPath_Populating(object sender, PopulatingEventArgs e)
        {
            txtPathInfo.ItemsSource = FindSuggestedDirectories(e.Parameter);
        }

        private static string[] FindSuggestedDirectories(string text)
        {
            if (string.IsNullOrEmpty(text) || !Path.IsPathFullyQualified(text))
            {
                return Array.Empty<string>();
            }

            int separator = Math.Max(text.LastIndexOf(Path.DirectorySeparatorChar), text.LastIndexOf(Path.AltDirectorySeparatorChar));
            if (separator < 0)
            {
                return Array.Empty<string>();
            }

            string directory = text.Substring(0, separator + 1);
            string prefix = text.Substring(separator + 1);
            try
            {
                return new DirectoryInfo(directory).EnumerateDirectories()
                    .Where(folder => !folder.Name.StartsWith(".", StringComparison.Ordinal)
                        && folder.Name.StartsWith(prefix, PathComparison)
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
}
