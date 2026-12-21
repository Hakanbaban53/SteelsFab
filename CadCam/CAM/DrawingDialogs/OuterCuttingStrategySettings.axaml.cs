using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Styling;
using Avalonia.Threading;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class OuterCuttingStrategySettings : UserControl
    {
        private readonly RadioButton[] strategies;
        private readonly RadioButton[] directions;

        public OuterCuttingStrategySettings()
        {
            InitializeComponent();
            SizeChanged += (_, e) =>
            {
                if (!e.WidthChanged)
                {
                    return;
                }

                bool compact = e.NewSize.Width < 560;
                Grid.SetRow(pnlCommonCutStrategy, compact ? 5 : 1);
                Grid.SetRowSpan(pnlCommonCutStrategy, compact ? 1 : 3);
                Grid.SetColumnSpan(pnlCommonCutStrategy, compact ? 4 : 1);
            };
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
                global::SteelsCAM.CadCam.CAM.DrawingDialogs.CuttingStrategyPreview.Update(imgStretegy, inner: false, strategies, directions, ActualThemeVariant == ThemeVariant.Dark);
            }
        }

        private void SelectRadio(object sender, PointerPressedEventArgs e)
        {
            if (sender is Control { Tag: RadioButton radio } icon && e.GetCurrentPoint(icon).Properties.IsLeftButtonPressed)
            {
                radio.IsChecked = true;
            }
        }
    }
}
