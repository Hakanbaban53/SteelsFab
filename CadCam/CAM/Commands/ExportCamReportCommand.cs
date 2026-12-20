using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.DrawingDialogs;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class ExportCamReportCommand : BaseCommand
    {
        private CamCanvas camCanvas;

        [CompilerGenerated]
        private string string_0;

        [CompilerGenerated]
        private string string_1;

        [CompilerGenerated]
        private bool bool_3;

        [CompilerGenerated]
        private CommonEnums.eApplicationMode eApplicationMode_0;

        [CompilerGenerated]
        private bool bool_4;

        public string ExportDirectory
        {
            [CompilerGenerated]
            get
            {
                return string_0;
            }
            [CompilerGenerated]
            set
            {
                string_0 = value;
            }
        }

        public string ExportFileNameOnly
        {
            [CompilerGenerated]
            get
            {
                return string_1;
            }
            [CompilerGenerated]
            set
            {
                string_1 = value;
            }
        }

        public bool IsQuickExport
        {
            [CompilerGenerated]
            get
            {
                return bool_3;
            }
            [CompilerGenerated]
            set
            {
                bool_3 = value;
            }
        }

        public CommonEnums.eApplicationMode ApplicationMode
        {
            [CompilerGenerated]
            get
            {
                return eApplicationMode_0;
            }
            [CompilerGenerated]
            set
            {
                eApplicationMode_0 = value;
            }
        }

        private bool ExportToExcel
        {
            [CompilerGenerated]
            get
            {
                return bool_4;
            }
            [CompilerGenerated]
            set
            {
                bool_4 = value;
            }
        }

        public override void Execute()
        {
            if (CanExecute())
            {
                CurrentCanvas.SetCommand(new NoneCommand());
                CurrentCanvas.DisableMouseMove();
                camCanvas = (CamCanvas)CurrentCanvas;
                if (camCanvas.ToolPath.Count < 2)
                {
                    Avalonia.Controls.Window parentWindow = CurrentCanvas.GetOwnerWindow();
                    DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("GENERATE_TOOLPATH_BEFORE_EXPORT_FILE"), CommonFunction.GetUIMessage("EXPORT_ERROR"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                }
                else if (ExportHelper.IsValidToExport(camCanvas))
                {
                    method_0();
                    CurrentCanvas.EnableMouseMove();
                }
            }
        }

        public ExportCamReportCommand(CommonEnums.eApplicationMode eApplicationMode_1)
        {
            ApplicationMode = eApplicationMode_1;
        }

        public ExportCamReportCommand(CommonEnums.eApplicationMode eApplicationMode_1, bool bool_5)
        {
            ExportToExcel = bool_5;
            ApplicationMode = eApplicationMode_1;
        }

        private void method_0()
        {
            Configuration configuration = Configuration.GetConfiguration();
            PdfExportSettings pdfExportSettings = configuration.PdfExportSettings;
            _ = pdfExportSettings.FileNamePrefix;
            string fileNameSuggestion = FileManager.GetFileNameSuggestion(configuration, CommonEnums.FileExtension.PDF);
            fileNameSuggestion.ToUpper().Equals(ExportFileNameOnly.Trim().ToUpper());
            camCanvas.NewDrawingObject = null;
            camCanvas.MCommandHelper.HandleCancelMove();
            string text = string.Empty;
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
            Path.GetDirectoryName(text);
            List<string> list = new();
            for (int i = 0; i < camCanvas.MultiSheetFileNames.Count; i++)
            {
                list.Add(text);
            }
            List<string> list_ = list;
            camCanvas.DataModel.RemoveSelectedObjects();
            camCanvas.SetFitToScreen();
            string name = camCanvas.SelectedPanel.Name;
            Func<int, string> func_ = null;
            if (!pdfExportSettings.IsAddNumberCounterForFileName)
            {
                func_ = method_1;
            }
            bool flag;
            using (new OverrideCursor(camCanvas))
            {
                flag = ReportHelper.CreateSheetReport(name, text, camCanvas, list_, pdfExportSettings, configuration.ExcelExportSettings, ExportToExcel, func_);
            }
            Avalonia.Controls.Window parentWindow = CurrentCanvas.GetOwnerWindow();
            if (flag)
            {
                Configuration.Save(configuration);
                Configuration.ReadAndUpdateLastJobConfig();
                DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("FILES_SAVED"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
            }
            else
            {
                DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("OPERATION_FAILED"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
            }
        }

        private string method_1(int int_0)
        {
            if (CurrentCanvas.ConfigurationSettings.PdfExportSettings.IsAddNumberCounterForFileName)
            {
                return string.Empty;
            }
            string exportDirectory = ExportDirectory;
            CommonEnums.FileExtension fileExtension = (!ExportToExcel) ? CommonEnums.FileExtension.PDF : CommonEnums.FileExtension.EXCEL;
            string text = string.Empty;
            using OverrideCursor cursor = new(camCanvas, Avalonia.Input.StandardCursorType.Arrow);
            SaveFileDialogWithPreview saveFileDialogWithPreview = new(ApplicationMode, fileExtension);
            saveFileDialogWithPreview.FileName = "";
            saveFileDialogWithPreview.InitialDirectory = exportDirectory;
            using (SaveFileDialogWithPreview saveFileDialogWithPreview2 = saveFileDialogWithPreview)
            {
                SheetInfo sheet = SerializationHelper.ProtoDeserialize<SheetInfo>(camCanvas.MultiSheetFileNames[int_0]);
                saveFileDialogWithPreview2.SetOutputPreview(sheet);
                saveFileDialogWithPreview2.cmbFileTypes.IsEnabled = false;
                if (saveFileDialogWithPreview2.ShowForSave())
                {
                    text = saveFileDialogWithPreview2.GetFilePath();
                    text = Path.ChangeExtension(text, Path.GetExtension(text).ToLower());
                }
            }
            return text;
        }
    }
}
