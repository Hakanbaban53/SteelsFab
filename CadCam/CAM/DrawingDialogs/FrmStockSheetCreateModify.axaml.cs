using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using System;
using Avalonia.Controls;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class FrmStockSheetCreateModify : Window
    {
        private readonly StockSheetEditor editor;

        public StockSheetInfo StockSheetInfo => editor.StockSheetInfo;
        public bool CanEditSheetProperties => editor.CanEditSheetProperties;
        public bool Accepted => editor.Accepted;

        public FrmStockSheetCreateModify() : this(new StockSheetInfo(), true)
        {
        }

        public FrmStockSheetCreateModify(StockSheetInfo sheet, bool creating)
        {
            ArgumentNullException.ThrowIfNull(sheet);
            InitializeComponent();
            DialogHelper.ApplyDialogResources(this);
            editor = new StockSheetEditor(sheet, creating);
            Title = editor.Title;
            FlowDirection = editor.FlowDirection;
            Content = editor;
            editor.Finished += Close;
        }
    }
}
