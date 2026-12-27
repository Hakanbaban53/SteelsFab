using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Styling;
using Avalonia.Threading;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class OuterCuttingStrategySettings : UserControl
    {
        private readonly RadioButton[] strategies;
        private readonly RadioButton[] directions;

        public OuterCuttingStrategySettings()
        {
            InitializeComponent();
            strategies = [rbtnOuterStrategy1, rbtnOuterStrategy2, rbtnOuterStrategy3, rbtnOuterStrategy4];
            directions = [rbOuterXPlusYPlus, rbOuterXPlusYMinus, rbOuterXMinusYPlus, rbOuterXMinusYMinus];
            Loaded += (_, _) => RefreshPreview();
            ActualThemeVariantChanged += (_, _) => RefreshPreview();
        }

        private void StrategyChanged(object sender, RoutedEventArgs e)
        {
            if (IsLoaded && sender is RadioButton { IsChecked: true })
            {
                Dispatcher.UIThread.Post(RefreshPreview);
            }
        }

        private void RefreshPreview()
        {
            if (IsLoaded)
            {
                CuttingStrategyPreview.Update(imgStretegy, inner: false, strategies, directions, ActualThemeVariant == ThemeVariant.Dark);
            }
        }
    }
}
