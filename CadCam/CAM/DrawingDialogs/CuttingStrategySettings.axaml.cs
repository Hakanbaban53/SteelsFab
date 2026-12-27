using Avalonia.Controls;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class CuttingStrategySettings : UserControl
    {
        public CuttingStrategySettings()
        {
            InitializeComponent();
            // Narrow screens stack the cards.
            SizeChanged += (_, e) => cards.Columns = e.NewSize.Width < 700 ? 1 : 2;
        }

        /// <summary>Common cutting has its own choice, and leaves the inner contours to the ordinary dialog.</summary>
        internal void ShowCommonCut(bool commonCut)
        {
            innerCard.IsVisible = !commonCut;
            commonCutCard.IsVisible = commonCut;
        }
    }
}
