using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs;
using System;
using System.Collections.Generic;
using System.IO;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using SteelsCAM.Localization;
using SteelsCAM.Data;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.Desktop.Windows
{
    internal partial class MyGallery : Window
    {
        private readonly string galleryPath;
        private UcGalleryPart? selectedPanel;

        public bool IsPerformOperation { get; private set; }
        public CommonEnums.EMyGalleryMode MyGalleryMode { get; }
        public string MyGalleryFileName { get; private set; } = null!;
        public List<string> SelectedShapesFileNames { get; } = [];

        public MyGallery() : this(CommonEnums.EMyGalleryMode.OPEN)
        {
        }

        public MyGallery(CommonEnums.EMyGalleryMode mode)
        {
            InitializeComponent();
            DialogHelper.ApplyDialogResources(this, "mygallery");
            lblFileName.Content = LocalizedText.Get("Wpf.sheetstockholding.Name");
            MyGalleryMode = mode;
            galleryPath = ApplicationPaths.MyGalleryDirectory;
            ShowModePanel();
            LoadGalleryParts();
        }

        private void ShowModePanel()
        {
            pnlEdit.IsVisible = MyGalleryMode == CommonEnums.EMyGalleryMode.OPEN;
            pnlSave.IsVisible = MyGalleryMode == CommonEnums.EMyGalleryMode.SAVE;
            pnlSelect.IsVisible = MyGalleryMode == CommonEnums.EMyGalleryMode.OpenFromCAM;
        }

        private void Window_Opened(object? sender, EventArgs e)
        {
            if (pnlSave.IsVisible)
            {
                _ = txtFileName.Focus();
            }
            else if (pnlEdit.IsVisible)
            {
                _ = btnEdit.Focus();
            }
        }

        private void LoadGalleryParts()
        {
            if (!Directory.Exists(galleryPath))
            {
                return;
            }

            string extension = CommonFunction.GetUIMessage("CCA_FILE_EXT");
            foreach (FileInfo file in FileManager.GetFiles(galleryPath, "*"))
            {
                if (!string.Equals(file.Extension, extension, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                UcGalleryPart part = new(file.FullName);
                part.PointerPressed += GalleryPartPressed;
                mainPanel.Children.Add(part);
            }
        }

        private void GalleryPartPressed(object? sender, PointerPressedEventArgs e)
        {
            UcGalleryPart? panel = (UcGalleryPart)sender!;
            if (!e.GetCurrentPoint(panel).Properties.IsLeftButtonPressed)
            {
                return;
            }

            if (e.ClickCount == 2 && MyGalleryMode != CommonEnums.EMyGalleryMode.SAVE)
            {
                ChooseGalleryPart(panel!);
                return;
            }

            if (MyGalleryMode == CommonEnums.EMyGalleryMode.OpenFromCAM)
            {
                bool selected = !SelectedShapesFileNames.Remove(panel!.FilePath);
                if (selected)
                {
                    SelectedShapesFileNames.Add(panel.FilePath);
                }

                panel.SetSelected(selected);
                return;
            }

            selectedPanel?.SetSelected(false);
            selectedPanel = panel!;
            panel!.SetSelected(true);
            MyGalleryFileName = panel.FilePath;
            if (MyGalleryMode == CommonEnums.EMyGalleryMode.SAVE)
            {
                txtFileName.Text = Path.GetFileNameWithoutExtension(panel.FileName);
            }
        }

        private void ChooseGalleryPart(UcGalleryPart panel)
        {
            MyGalleryFileName = panel.FilePath;
            if (MyGalleryMode == CommonEnums.EMyGalleryMode.OpenFromCAM && !SelectedShapesFileNames.Contains(panel.FilePath))
            {
                SelectedShapesFileNames.Add(panel.FilePath);
            }

            IsPerformOperation = true;
            Close();
        }

        private void SelectButton_Click(object? sender, RoutedEventArgs e)
        {
            bool hasSelection = MyGalleryMode == CommonEnums.EMyGalleryMode.OpenFromCAM
                ? SelectedShapesFileNames.Count > 0
                : selectedPanel != null;
            if (hasSelection)
            {
                IsPerformOperation = true;
                Close();
            }
            else
            {
                ShowValidation("SELECT_FILE");
            }
        }

        private void SelectCancelButton_Click(object? sender, RoutedEventArgs e)
        {
            Close();
        }

        private void SaveButton_Click(object? sender, RoutedEventArgs e)
        {
            SaveGalleryFile();
        }

        private void SaveGalleryFile()
        {
            string? fileName = txtFileName.Text;
            if (string.IsNullOrWhiteSpace(fileName))
            {
                ShowValidation("ENTER_FILE_NAME");
                return;
            }

            string extension = Path.GetExtension(fileName);
            string galleryExtension = CommonFunction.GetUIMessage("CCA_FILE_EXT");
            if (fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || fileName.Contains('/', StringComparison.Ordinal) || fileName.Contains('\\', StringComparison.Ordinal)
                || (extension.Length > 0 && !string.Equals(extension, galleryExtension, StringComparison.OrdinalIgnoreCase)))
            {
                ShowValidation("FILE_FORMAT");
                return;
            }

            _ = Directory.CreateDirectory(galleryPath);
            MyGalleryFileName = Path.Combine(galleryPath, extension.Length == 0 ? fileName + galleryExtension : fileName);
            IsPerformOperation = true;
            Close();
        }

        private void ShowValidation(string key)
        {
            string message = CommonFunction.GetUIMessage(key);
            _ = DialogHelper.ShowMessage(this, message, message, icon: CommonEnums.MessageBoxIcon.Information);
        }

        private void Window_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                e.Handled = true;
                Close();
            }
        }
    }
}
