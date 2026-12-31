using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;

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
            // Loaded is not raised for a page that enters the window while another Loaded handler runs.
            AttachedToVisualTree += (_, _) => RefreshPreview();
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
            if (sender is RadioButton { IsChecked: true })
            {
                Dispatcher.UIThread.Post(RefreshPreview);
            }
        }

        private void RefreshPreview()
        {
            // Entering the window draws it, so the choices set before that need no picture of their own.
            if (!this.IsAttachedToVisualTree())
            {
                return;
            }

            CuttingStrategyPreview.Update(imgPreview, inner, strategies, directions, ActualThemeVariant == ThemeVariant.Dark);
        }
    }
}
