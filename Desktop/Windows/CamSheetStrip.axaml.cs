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

        /// <param name="columns">How many cards stand side by side.</param>
        /// <param name="touch">Whether fingers use the cards, which then get taller fields.</param>
        internal void SetLayout(int columns, bool touch)
        {
            pnlMultiSheet.Columns = columns;
            Classes.Set("touch", touch);
        }

        internal void RefreshPreviews()
        {
            foreach (UcSheetInfo card in pnlMultiSheet.Children.Cast<UcSheetInfo>())
            {
                card.SetStaticSheetImage();
            }
        }
    }
}
