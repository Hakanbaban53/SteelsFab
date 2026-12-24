using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Globalization;
using System.IO;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using SteelsCAM.Localization;

namespace SteelsCAM.CadCam.Shared.DrawingDialogs
{
    internal partial class FolderSelectionDialog : Window
    {
        public FolderSelectionDialog()
        {
            InitializeComponent();
        }

        internal FolderSelectionDialog(string title, string? initialDirectory, bool allowNewFolder) : this()
        {
            Title = title;
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            DialogHelper.ApplyDialogResources(this);
            selectButton.Content = LocalizedText.Get("Common.Ok");
            cancelButton.Content = LocalizedText.Get("Common.Cancel");
            folderBrowser.AllowFolderOperations = allowNewFolder;
            folderBrowser.CancelRequested += Close;
            if (Directory.Exists(initialDirectory))
            {
                folderBrowser.SetSelectedFilePath(initialDirectory);
            }
        }

        protected override void OnOpened(EventArgs e)
        {
            base.OnOpened(e);
            folderBrowser.FocusPath();
        }

        protected override void OnClosed(EventArgs e)
        {
            folderBrowser.CancelRequested -= Close;
            folderBrowser.Dispose();
            base.OnClosed(e);
        }

        private void Select_Click(object sender, RoutedEventArgs e)
        {
            if (folderBrowser.TryGetCurrentDirectory(out string path))
            {
                Close(path);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
