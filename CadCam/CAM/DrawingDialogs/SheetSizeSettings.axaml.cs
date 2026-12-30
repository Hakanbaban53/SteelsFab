using Avalonia;
using Avalonia.Controls;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class SheetSizeSettings : UserControl
    {
        public SheetSizeSettings()
        {
            InitializeComponent();
        }

        private void UpdateLayoutForSize(object sender, SizeChangedEventArgs e)
        {
            StackPreview(e.NewSize, sheetLayout, sheetPreview, sheetFields, sheetInputs, stackedHeight: 128);
        }

        /// <summary>Shows the preview beside the fields, or below them where the two do not fit side by side.</summary>
        internal static void StackPreview(Size size, Grid layout, Control preview, Control fields, Panel inputs, double stackedHeight)
        {
            bool stack = size.Width < 500 || size.Height < 240;
            if (stack == (preview.Parent == inputs))
            {
                return;
            }

            layout.ColumnDefinitions[1].Width = new GridLength(stack ? 0 : 276);
            Grid.SetColumn(fields, stack ? 0 : 1);
            preview.Margin = stack ? new Thickness(0, 8, 0, 0) : new Thickness(0, 0, 12, 0);
            preview.Height = stack ? stackedHeight : double.NaN;
            if (stack)
            {
                _ = layout.Children.Remove(preview);
                inputs.Children.Add(preview);
            }
            else
            {
                _ = inputs.Children.Remove(preview);
                layout.Children.Insert(0, preview);
            }
        }
    }
}
