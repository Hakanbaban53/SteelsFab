using Avalonia.Controls;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public sealed partial class UcCursorToolTip : UserControl
    {
        public UcCursorToolTip()
        {
            InitializeComponent();
        }

        internal void SetToolTip(string text)
        {
            toolTipText.Text = text.Trim();
        }
    }
}
