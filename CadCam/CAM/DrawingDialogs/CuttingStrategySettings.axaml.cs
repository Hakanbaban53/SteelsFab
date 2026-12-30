using Avalonia.Controls;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class CuttingStrategySettings : UserControl
    {
        public CuttingStrategySettings()
        {
            InitializeComponent();
            // Narrow screens stack the cards.
            SizeChanged += (_, e) =>
            {
                bool stack = e.NewSize.Width < 700;
                cards.ColumnDefinitions[1].Width = stack ? new GridLength(0) : GridLength.Star;
                foreach (Border card in new[] { innerCard, commonCutCard })
                {
                    Grid.SetColumn(card, stack ? 0 : 1);
                    Grid.SetRow(card, stack ? 1 : 0);
                }
            };
        }

        /// <summary>Common cutting has its own choice, and leaves the inner contours to the ordinary dialog.</summary>
        internal void ShowCommonCut(bool commonCut)
        {
            innerCard.IsVisible = !commonCut;
            commonCutCard.IsVisible = commonCut;
        }
    }
}
