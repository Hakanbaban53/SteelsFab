using Avalonia;
using Avalonia.Controls;
using Avalonia.Input.TextInput;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class SheetSizeSettings : UserControl
    {
        public SheetSizeSettings()
        {
            InitializeComponent();
        }

        internal void UseTouchLayout()
        {
            Classes.Add("touch");
            TextInputOptions.SetContentType(txtSheetWidth, TextInputContentType.Number);
            TextInputOptions.SetContentType(txtSheetHeight, TextInputContentType.Number);
        }

        private void UpdateLayoutForSize(object sender, SizeChangedEventArgs e)
        {
            bool stack = e.NewSize.Width < 500 || e.NewSize.Height < 240;
            if (stack == (sheetPreview.Parent == sheetInputs))
            {
                return;
            }

            sheetLayout.ColumnDefinitions[1].Width = new GridLength(stack ? 0 : 276);
            Grid.SetColumn(sheetFields, stack ? 0 : 1);
            sheetPreview.Margin = stack ? new Thickness(0, 8, 0, 0) : new Thickness(0, 0, 12, 0);
            sheetPreview.Height = stack ? 128 : double.NaN;
            if (stack)
            {
                _ = sheetLayout.Children.Remove(sheetPreview);
                sheetInputs.Children.Add(sheetPreview);
            }
            else
            {
                _ = sheetInputs.Children.Remove(sheetPreview);
                sheetLayout.Children.Insert(0, sheetPreview);
            }
        }
    }
}
