using System;
using System.IO;
using System.Linq;
using Avalonia.Controls;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class UcDesktopFolderBrowser
    {
        private void FolderPath_Populating(object sender, PopulatingEventArgs e)
        {
            txtPathInfo.ItemsSource = FindSuggestedDirectories(e.Parameter);
        }

        private static string[] FindSuggestedDirectories(string? text)
        {
            if (string.IsNullOrEmpty(text) || !Path.IsPathFullyQualified(text))
            {
                return [];
            }

            int separator = Math.Max(text.LastIndexOf(Path.DirectorySeparatorChar, StringComparison.Ordinal), text.LastIndexOf(Path.AltDirectorySeparatorChar, StringComparison.Ordinal));
            if (separator < 0)
            {
                return [];
            }

            string directory = text[..(separator + 1)];
            string prefix = text[(separator + 1)..];
            try
            {
                return [.. new DirectoryInfo(directory).EnumerateDirectories()
                    .Where(folder => !folder.Name.StartsWith('.', StringComparison.Ordinal)
                        && folder.Name.StartsWith(prefix, PathComparison)
                        && (folder.Attributes & FileAttributes.Hidden) == 0)
                    .Select(folder => directory + folder.Name)];
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException
                or ArgumentException or NotSupportedException)
            {
                return [];
            }
        }
    }
}
