using Avalonia.Controls;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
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
