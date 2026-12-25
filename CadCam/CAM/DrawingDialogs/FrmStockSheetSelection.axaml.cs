using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using Avalonia.Controls;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class FrmStockSheetSelection : Window
    {
        private readonly StockSheetSelection selection;

        public StockSheetInfo? SelectedStockSheetInfo => selection.SelectedStockSheetInfo;
        public bool Accepted => selection.Accepted;

        public FrmStockSheetSelection()
        {
            InitializeComponent();
            DialogHelper.ApplyDialogResources(this, "frmstocksheetselection");
            selection = new StockSheetSelection();
            Content = selection;
            FlowDirection = selection.FlowDirection;
            selection.Finished += Close;
            selection.ShowMessage = (message, title, buttons, icon) =>
                DialogHelper.ShowOwnedMessageAsync(this, message, title, buttons, icon);
            selection.EditSheet = async (sheet, creating) =>
            {
                FrmStockSheetCreateModify editor = new(sheet, creating);
                DialogHelper.FitToWorkingArea(this, editor);
                await editor.ShowDialog(this).ConfigureAwait(true);
                return editor.Accepted;
            };
            selection.ExportStock = async (name, save) =>
            {
                using SaveFileDialogWithPreview dialog = new(CommonEnums.EApplicationMode.CAM, CommonEnums.FileExtension.EXCEL)
                {
                    Title = (string?)Resources["ExportExcel"],
                    FileName = name,
                    InitialDirectory = Configuration.GetConfiguration().ExportDirectoryPath.Trim(),
                    SelectPathOnly = true
                };
                return dialog.ShowForSave(this) ? await save(dialog.GetFilePath()).ConfigureAwait(true) : null;
            };
        }
    }
}
