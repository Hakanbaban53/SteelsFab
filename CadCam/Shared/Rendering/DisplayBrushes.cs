using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace SteelsCAM.CadCam.Shared.Rendering
{
    internal sealed class DisplayBrushes(DisplayColors colors)
    {
        public DisplayColors DisplayColor { get; } = colors;
        public IBrush DrawingBrush => DisplayColor.GetBrush(DisplayColor.DrawingColor);
        public IBrush SelectedObjectBrush => DisplayColor.GetBrush(DisplayColor.SelectedObjectColor);
        public IBrush MarkingBrush => DisplayColor.GetBrush(DisplayColor.MarkingColor);
        public IBrush OpenShapeBrush => DisplayColor.GetBrush(DisplayColor.OpenShapeColor);
        public IBrush GuideLineBrush => DisplayColor.GetBrush(DisplayColor.GuideLineColor);
        public static IBrush ErrorBrush => DisplayColors.ErrorBrush;
        public ISolidColorBrush RulerPositiveBrush { get; } = new ImmutableSolidColorBrush(Colors.Red, 0.1);
        public ISolidColorBrush RulerNegativeBrush { get; } = new ImmutableSolidColorBrush(Colors.Blue, 0.1);
    }
}
