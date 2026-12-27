using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Styling;
using Avalonia.Threading;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    /// <summary>Picks where cutting starts and which way it runs, with a preview of the path.</summary>
    internal partial class CuttingStrategyPicker : UserControl
    {
        private readonly RadioButton[] strategies;
        private readonly RadioButton[] directions;
        private bool inner;

        public CuttingStrategyPicker()
        {
            InitializeComponent();
            strategies = [rbtnStrategy1, rbtnStrategy2, rbtnStrategy3, rbtnStrategy4, rbtnStrategy5];
            directions = [rbXPlusYPlus, rbXPlusYMinus, rbXMinusYPlus, rbXMinusYMinus];
            Loaded += (_, _) => RefreshPreview();
            ActualThemeVariantChanged += (_, _) => RefreshPreview();
        }

        /// <summary>Whether this picks the order of the inner contours, which can also follow the contour.</summary>
        public bool Inner
        {
            get => inner;
            set => inner = rbtnStrategy5.IsVisible = value;
        }

        private void ChoiceChanged(object? sender, RoutedEventArgs e)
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
                CuttingStrategyPreview.Update(imgPreview, inner, strategies, directions, ActualThemeVariant == ThemeVariant.Dark);
            }
        }
    }
}
