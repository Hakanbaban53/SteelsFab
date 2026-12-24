using Avalonia.Controls;
using Avalonia.Media;

namespace SteelsCAM.CadCam.Shared.DrawingDialogs
{
    internal partial class ObjectSnapSettings : UserControl
    {
        public ObjectSnapSettings()
        {
            InitializeComponent();
        }

        private void SnapSettingsSizeChanged(object sender, SizeChangedEventArgs e)
        {
            Classes.Set("narrow", e.NewSize.Width < 540);
        }

        internal Color CanvasBackground
        {
            set
            {
                cpSnapPointColor.CanvasBackground = value;
                cpAcquiredSnapPointColor.CanvasBackground = value;
                cpTrackLineColor.CanvasBackground = value;
            }
        }
    }
}
