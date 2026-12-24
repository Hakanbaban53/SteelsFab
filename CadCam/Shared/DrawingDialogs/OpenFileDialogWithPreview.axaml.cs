using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using Avalonia.Controls;

namespace SteelsCAM.CadCam.Shared.DrawingDialogs
{
    internal sealed partial class OpenFileDialogWithPreview : Window, IDisposable
    {
        private readonly OpenFileSelection selection;
        private readonly string? initialDirectory;
        private readonly bool allowMultiple;

        public List<string> SelectedFiles => selection.SelectedFiles;
        public int MaterialThicknessId { get => selection.MaterialThicknessId; set => selection.MaterialThicknessId = value; }
        public List<SheetStockDetails>? SelectedSSHFilesStockInfo => selection.SelectedSSHFilesStockInfo;

        public OpenFileDialogWithPreview() : this(CommonEnums.FileExtension.DXF)
        {
        }

        public OpenFileDialogWithPreview(params CommonEnums.FileExtension[] extensions) : this(null, false, null, false, extensions)
        {
        }

        public OpenFileDialogWithPreview(CamCanvas? canvas, params CommonEnums.FileExtension[] extensions)
            : this(canvas, false, null, false, extensions)
        {
        }

        internal OpenFileDialogWithPreview(string? directory, bool allowMultiple, params CommonEnums.FileExtension[] extensions)
            : this(null, true, directory, allowMultiple, extensions)
        {
        }

        private OpenFileDialogWithPreview(CamCanvas? canvas, bool fileSystemOnly, string? directory, bool allowMultiple,
            CommonEnums.FileExtension[] extensions)
        {
            InitializeComponent();
            DialogHelper.ApplyDialogResources(this, "openfiledialogwithpreview");
            initialDirectory = directory;
            this.allowMultiple = allowMultiple;
            selection = new OpenFileSelection(canvas, fileSystemOnly, extensions);
            FlowDirection = selection.FlowDirection;
            Content = selection;
            selection.Finished += Close;
            Closed += (_, _) => selection.Stop();
        }

        protected override void OnOpened(EventArgs e)
        {
            base.OnOpened(e);
            selection.Start();
            selection.OpenDirectory(initialDirectory, allowMultiple);
        }

        internal bool OpenForSelection(Window? owner = null)
        {
            if (owner == null)
            {
                DialogHelper.ShowAvaloniaDialog(null, this);
            }
            else
            {
                DialogHelper.ShowOwnedAvaloniaDialog(owner, this);
            }

            return SelectedFiles.Count > 0;
        }

        public void Dispose()
        {
            if (IsVisible)
            {
                Close();
            }

            selection.Dispose();
        }
    }
}
