using SteelsCAM.CadCam.CAM.DrawingDialogs;
using System.Linq;
using Avalonia.Controls;

namespace SteelsCAM.Desktop.Windows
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
