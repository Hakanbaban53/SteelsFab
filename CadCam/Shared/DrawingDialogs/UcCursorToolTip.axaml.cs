using Avalonia.Controls;

namespace SteelsCAM.CadCam.Shared.DrawingDialogs
{
    internal sealed partial class UcCursorToolTip : UserControl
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
