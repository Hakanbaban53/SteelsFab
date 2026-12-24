using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.Shared.Core;
using System.Diagnostics;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;
using SteelsCAM.CadCam.CAM.Commands;

namespace SteelsCAM.CadCam.CAM.DrawingDialogs
{
    internal partial class FrmStockSheetSaveDialogNew : Window
    {
        public RemnantCommand.SaveSheetStockDelegate? SaveSheetStockDelegate { get; set; }

        public FrmStockSheetSaveDialogNew() : this(new StockHelper.DummyUsedSheetInfo())
        {
        }

        public FrmStockSheetSaveDialogNew(StockHelper.DummyUsedSheetInfo sheets) : this(new RemnantSavePreview(sheets))
        {
            ((RemnantSavePreview?)Content ?? throw new UnreachableException("RemnantSavePreview has no value.")).SaveStock = sheet => Task.FromResult(SaveSheetStockDelegate?.Invoke(sheet, false) == true);
        }

        internal FrmStockSheetSaveDialogNew(RemnantSavePreview preview)
        {
            InitializeComponent();
            DialogHelper.ApplyDialogResources(this);
            Title = RemnantSavePreview.Title;
            FlowDirection = preview.FlowDirection;
            Content = preview;
            preview.Finished += Close;
            KeyDown += (_, e) =>
            {
                if (e.Key != Key.Escape)
                {
                    return;
                }

                e.Handled = true;
                if (preview.TryDismiss())
                {
                    Close();
                }
            };
            Closed += (_, _) =>
            {
                preview.Finished -= Close;
                preview.Dispose();
            };
        }
    }
}
