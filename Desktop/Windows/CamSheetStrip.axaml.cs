using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.Localization;
using System;
using System.Globalization;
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

        /// <param name="width">The width the cards share.</param>
        /// <param name="touch">Whether fingers use the cards, which then show their controls on the selected sheet only.</param>
        internal void SetLayout(double width, bool touch)
        {
            int columns = Math.Max(1, (int)(width / 300));
            // The selected card is taller, so the cards wrap instead of sharing one height.
            pnlMultiSheet.ItemWidth = Math.Max(0, Math.Floor((width - (pnlMultiSheet.ItemSpacing * (columns - 1))) / columns));
            if (touch != Classes.Contains("touch"))
            {
                Classes.Set("touch", touch);
                RefreshPreviews();
            }
        }

        internal void ShowTitles()
        {
            for (int i = 0; i < pnlMultiSheet.Children.Count; i++)
            {
                ((UcSheetInfo)pnlMultiSheet.Children[i]).ShowTitle(string.Format(CultureInfo.CurrentCulture,
                    LocalizedText.GetRequired("Wpf.mainwindow.CamDeleteSheetIndex"), i + 1));
            }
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
