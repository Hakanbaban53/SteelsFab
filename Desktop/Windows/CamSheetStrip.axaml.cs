using SteelsFab.CadCam.CAM.DrawingDialogs;
using System.Linq;
using Avalonia.Controls;

namespace SteelsFab.Desktop.Windows
{
    internal partial class CamSheetStrip : UserControl
    {
        public CamSheetStrip()
        {
            InitializeComponent();
        }

        internal Panel SheetCards => pnlMultiSheet;

        internal void RefreshPreviews()
        {
            foreach (UcSheetInfo card in pnlMultiSheet.Children.Cast<UcSheetInfo>())
            {
                card.SetStaticSheetImage();
            }
        }
    }
}
