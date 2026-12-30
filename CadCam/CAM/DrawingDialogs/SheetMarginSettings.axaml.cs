using Avalonia.Controls;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class SheetMarginSettings : UserControl
    {
        public SheetMarginSettings()
        {
            InitializeComponent();
        }

        private void UpdateLayoutForSize(object sender, SizeChangedEventArgs e)
        {
            SheetSizeSettings.StackPreview(e.NewSize, marginLayout, marginPreview, marginFields, marginInputs, stackedHeight: 170);
        }
    }
}
