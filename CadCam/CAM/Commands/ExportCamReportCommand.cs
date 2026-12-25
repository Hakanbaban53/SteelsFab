using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using SteelsFab.CadCam.CAM.Reports;
using SteelsFab.CadCam.CAM.Sheets;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ExportCamReportCommand : BaseCommand
    {
        private CamCanvas? executingCanvas;

        private CamCanvas ExecutingCanvas => executingCanvas
            ?? throw new InvalidOperationException("The report export has not been started.");

        [field: CompilerGenerated]
        public string ExportDirectory
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = string.Empty;

        [field: CompilerGenerated]
        public string ExportFileNameOnly
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = string.Empty;

        [field: CompilerGenerated]
        public bool IsQuickExport
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public CommonEnums.EApplicationMode ApplicationMode
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private bool ExportToExcel
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public override void Execute()
        {
            if (CanExecute())
            {
                CurrentCanvas.SetCommand(new NoneCommand());
                CurrentCanvas.DisableMouseMove();
                executingCanvas = (CamCanvas)CurrentCanvas;
                if (ExecutingCanvas.ToolPath.Count < 2)
                {
                    Avalonia.Controls.Window? parentWindow = CurrentCanvas.GetOwnerWindow();
                    _ = DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("GENERATE_TOOLPATH_BEFORE_EXPORT_FILE"), CommonFunction.GetUIMessage("EXPORT_ERROR"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                }
                else if (ExportHelper.IsValidToExport(ExecutingCanvas))
                {
                    Method0();
                    CurrentCanvas.EnableMouseMove();
                }
            }
        }

        public ExportCamReportCommand(CommonEnums.EApplicationMode eApplicationMode1)
        {
            ApplicationMode = eApplicationMode1;
        }

        public ExportCamReportCommand(CommonEnums.EApplicationMode eApplicationMode1, bool bool5)
        {
            ExportToExcel = bool5;
            ApplicationMode = eApplicationMode1;
        }

        private void Method0()
        {
            Configuration configuration = Configuration.GetConfiguration();
            PdfExportSettings pdfExportSettings = configuration.PdfExportSettings;
            _ = pdfExportSettings.FileNamePrefix;
            string fileNameSuggestion = FileManager.GetFileNameSuggestion(configuration, CommonEnums.FileExtension.PDF);
            _ = fileNameSuggestion.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals(ExportFileNameOnly.Trim().ToUpper(System.Globalization.CultureInfo.CurrentCulture), StringComparison.Ordinal);
            ExecutingCanvas.NewDrawingObject = null;
            ExecutingCanvas.MCommandHelper.HandleCancelMove();
            string? text = string.Empty;
            if (ExportToExcel)
            {
                text = Path.Combine(ExportDirectory, ExportFileNameOnly + ".xlsx");
            }
            else if (!IsQuickExport)
            {
                text = FileManager.SelectSaveFile(ExportDirectory, string.Empty, CommonEnums.FileExtension.PDF);
                if (text == null)
                {
                    return;
                }
            }
            else
            {
                text = Path.Combine(ExportDirectory, ExportFileNameOnly + ".PDF");
            }
            _ = Path.GetDirectoryName(text);
            List<string> list = [];
            for (int i = 0; i < ExecutingCanvas.MultiSheetFileNames.Count; i++)
            {
                list.Add(text);
            }
            List<string> list_ = list;
            ExecutingCanvas.DataModel.RemoveSelectedObjects();
            CamCanvas.SetFitToScreen();
            if (ExecutingCanvas.SelectedPanel is not { } selectedPanel)
            {
                return;
            }

            string name = selectedPanel.Name;
            Func<int, string>? func_ = null;
            if (!pdfExportSettings.IsAddNumberCounterForFileName)
            {
                func_ = Method_1;
            }
            bool flag;
            using (new OverrideCursor(ExecutingCanvas))
            {
                flag = ReportHelper.CreateSheetReport(name, text, ExecutingCanvas, list_, pdfExportSettings, configuration.ExcelExportSettings, ExportToExcel, func_);
            }
            Avalonia.Controls.Window? parentWindow = CurrentCanvas.GetOwnerWindow();
            if (flag)
            {
                Configuration.Save(configuration);
                Configuration.ReadAndUpdateLastJobConfig();
                _ = DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("FILES_SAVED"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
            }
            else
            {
                _ = DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("OPERATION_FAILED"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
            }
        }

        private string Method_1(int int_0)
        {
            if (CurrentCanvas.ConfigurationSettings.PdfExportSettings.IsAddNumberCounterForFileName)
            {
                return string.Empty;
            }
            string exportDirectory = ExportDirectory;
            CommonEnums.FileExtension fileExtension = (!ExportToExcel) ? CommonEnums.FileExtension.PDF : CommonEnums.FileExtension.EXCEL;
            string text = string.Empty;
            using OverrideCursor cursor = new(ExecutingCanvas, Avalonia.Input.StandardCursorType.Arrow);
            SaveFileDialogWithPreview saveFileDialogWithPreview = new(ApplicationMode, fileExtension)
            {
                FileName = "",
                InitialDirectory = exportDirectory
            };
            using (SaveFileDialogWithPreview saveFileDialogWithPreview2 = saveFileDialogWithPreview)
            {
                SheetInfo sheet = SerializationHelper.ProtoDeserialize<SheetInfo>(ExecutingCanvas.MultiSheetFileNames[int_0])
                    ?? throw new InvalidDataException("The sheet to export could not be read.");
                saveFileDialogWithPreview2.SetOutputPreview(sheet);
                saveFileDialogWithPreview2.cmbFileTypes.IsEnabled = false;
                if (saveFileDialogWithPreview2.ShowForSave())
                {
                    text = saveFileDialogWithPreview2.GetFilePath();
                    text = Path.ChangeExtension(text, Path.GetExtension(text).ToLower(System.Globalization.CultureInfo.CurrentCulture));
                }
            }
            return text;
        }
    }
}
