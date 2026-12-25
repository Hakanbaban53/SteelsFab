using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class UcFileExplorer : UserControl
    {
        public delegate void delOnFileDoubleClick();

        public delegate void delOnSelectionChanged();

        public delegate void MultipleFilesSelected();

        public string SelectedFilePath => lstFiles.SelectedItem is KeyValuePair<string, string> file
            ? file.Key : string.Empty;

        public List<string>? SelectedFilePaths => (lstFiles.SelectedItems ?? throw new UnreachableException("SelectedItems has no value.")).Count <= 0
                    ? null
                    : [.. from item in lstFiles.SelectedItems.OfType<KeyValuePair<string, string>>()
                          select item.Key];

        public event delOnFileDoubleClick? OnFileDoubleClick;

        public event delOnSelectionChanged? OnSelectionChanged;

        public event MultipleFilesSelected? OnMultipleFilesSelected;

        public void SetSelectionMode(SelectionMode mode)
        {
            lstFiles.SelectionMode = mode;
        }

        public UcFileExplorer()
        {
            InitializeComponent();
        }

        public void BindFiles(string directoryPath, string searchPattern)
        {
            string[] files = [];
            if (Directory.Exists(directoryPath))
            {
                ArgumentNullException.ThrowIfNull(searchPattern);
                files = GetFiles(directoryPath, searchPattern);
            }
            StringComparer comparer = OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;
            lstFiles.ItemsSource = files.Distinct(comparer)
                .Select(file => new KeyValuePair<string, string>(file, Path.GetFileName(file))).ToList();
            emptyFiles.IsVisible = files.Length == 0;
        }

        private static string[] GetFiles(string path, string searchPattern)
        {
            try
            {
                EnumerationOptions options = new()
                {
                    AttributesToSkip = 0,
                    MatchCasing = MatchCasing.CaseInsensitive,
                    MatchType = MatchType.Win32
                };
                string[] files = [.. searchPattern.Split('|').SelectMany(pattern => Directory.GetFiles(path, pattern, options))];
                Array.Sort(files);
                return files;
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException)
            {
                Trace.TraceWarning(error.Message);
                return [];
            }
        }

        private void OnFilesMouseDoubleClick(object sender, TappedEventArgs e)
        {
            if (e.Source is Visual source && source.FindAncestorOfType<ListBoxItem>(includeSelf: true) is { IsSelected: true })
            {
                OnFileDoubleClick?.Invoke();
                e.Handled = true;
            }
        }

        private void OnFilesSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            OnSelectionChanged?.Invoke();
        }

        private void OnFilesKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && (lstFiles.SelectedItems ?? throw new UnreachableException("SelectedItems has no value.")).Count != 0 && OnMultipleFilesSelected != null)
            {
                OnMultipleFilesSelected();
                e.Handled = true;
            }
        }
    }
}
