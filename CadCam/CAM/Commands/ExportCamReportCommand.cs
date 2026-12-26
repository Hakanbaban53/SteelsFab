using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using System;
using System.Collections.Generic;
using System.IO;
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

        public string ExportDirectory { get; set; } = string.Empty;

        public string ExportFileNameOnly { get; set; } = string.Empty;

        public bool IsQuickExport { get; set; }

        /// <summary>Names each separate sheet report without opening the save window.</summary>
        internal Func<int, string>? NameSheetFile { get; init; }

        public CommonEnums.EApplicationMode ApplicationMode { get; set; }

        private bool ExportToExcel { get; set; }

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
                    ExportReport();
                    CurrentCanvas.EnableMouseMove();
                }
            }
        }

        public ExportCamReportCommand(CommonEnums.EApplicationMode applicationMode)
        {
            ApplicationMode = applicationMode;
        }

        public ExportCamReportCommand(CommonEnums.EApplicationMode applicationMode, bool exportToExcel)
        {
            ExportToExcel = exportToExcel;
            ApplicationMode = applicationMode;
        }

        private void ExportReport()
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
            List<string> texts = list;
            ExecutingCanvas.DataModel.RemoveSelectedObjects();
            CamCanvas.SetFitToScreen();
            if (ExecutingCanvas.SelectedPanel is not { } selectedPanel)
            {
                return;
            }

            string name = selectedPanel.Name;
            Func<int, string>? callback = null;
            if (!pdfExportSettings.IsAddNumberCounterForFileName)
            {
                callback = NameSheetFile ?? GetReportFilePath;
            }
            bool flag;
            using (new OverrideCursor(ExecutingCanvas))
            {
                flag = ReportHelper.CreateSheetReport(name, text, ExecutingCanvas, texts, pdfExportSettings, configuration.ExcelExportSettings, ExportToExcel, callback);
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

        private string GetReportFilePath(int index)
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
            using (SaveFileDialogWithPreview otherSaveFileDialogWithPreview = saveFileDialogWithPreview)
            {
                SheetInfo sheet = SerializationHelper.ProtoDeserialize<SheetInfo>(ExecutingCanvas.MultiSheetFileNames[index])
                    ?? throw new InvalidDataException("The sheet to export could not be read.");
                otherSaveFileDialogWithPreview.SetOutputPreview(sheet);
                otherSaveFileDialogWithPreview.cmbFileTypes.IsEnabled = false;
                if (otherSaveFileDialogWithPreview.ShowForSave())
                {
                    text = otherSaveFileDialogWithPreview.GetFilePath();
                    text = Path.ChangeExtension(text, Path.GetExtension(text).ToLower(System.Globalization.CultureInfo.CurrentCulture));
                }
            }
            return text;
        }
    }
}
