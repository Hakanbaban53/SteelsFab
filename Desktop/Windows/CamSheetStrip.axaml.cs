using System.Linq;
using Avalonia.Controls;
using SteelsCAM.CadCam.DrawingDialogs;

namespace SteelsCAM.Desktop
{
    internal partial class CamSheetStrip : UserControl
    {
        public CamSheetStrip()
        {
            InitializeComponent();
        }

        internal StackPanel SheetCards => pnlMultiSheet;

        internal void RefreshPreviews()
        {
            foreach (UcSheetInfo card in pnlMultiSheet.Children.Cast<UcSheetInfo>())
            {
                card.SetStaticSheetImage();
            }
        }
    }
}
