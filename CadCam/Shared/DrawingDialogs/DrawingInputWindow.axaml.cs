using SteelsCAM.CadCam.CAM.DrawingDialogs;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using Avalonia.Controls;
using Avalonia.Input;

namespace SteelsCAM.CadCam.Shared.DrawingDialogs
{
    internal partial class DrawingInputWindow : Window
    {
        private readonly DrawingInputForm form;

        public object? SelectedObject => form.SelectedObject;
        internal bool Accepted => form.Accepted;

        public DrawingInputWindow() : this(null, false, false)
        {
        }

        public DrawingInputWindow(object? inputParameter, bool showMouseInput, bool inlineActions)
        {
            InitializeComponent();
            form = new DrawingInputForm(inputParameter, showMouseInput, inlineActions);
            Content = form;
            FlowDirection = form.FlowDirection;
            form.Finished += Close;

            if (inputParameter is NewSheetInputParam sheet)
            {
                form.SelectStock = async () =>
                {
                    FrmStockSheetSelection dialog = new();
                    DialogHelper.FitToWorkingArea(this, dialog);
                    await dialog.ShowDialog(this).ConfigureAwait(true);
                    if (dialog is { Accepted: true, SelectedStockSheetInfo: StockSheetInfo selected })
                    {
                        sheet.SelectStock(selected);
                        form.Accept();
                    }
                };
                form.ImportSheet = async () =>
                {
                    using OpenFileDialogWithPreview selector = new(CommonEnums.FileExtension.DXF);
                    DialogHelper.FitToWorkingArea(this, selector);
                    await selector.ShowDialog(this).ConfigureAwait(true);
                    if (selector.SelectedFiles.Count == 0)
                    {
                        return;
                    }

                    if (sheet.TryImportDxf(selector.SelectedFiles[0]))
                    {
                        form.Accept();
                    }
                    else
                    {
                        _ = await ImportDxfHelper.ShowFailedToLoadDXFSheetAsync(this).ConfigureAwait(true);
                    }
                };
            }
        }

        protected override void OnOpened(EventArgs e)
        {
            base.OnOpened(e);
            if (SelectedObject == null)
            {
                Close();
            }
            else
            {
                form.FocusFirstField();
            }
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                e.Handled = true;
                Close();
            }
        }
    }
}
