using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using SteelsFab.CadCam.Shared.Graphics.Scene3D;

namespace SteelsFab.Simulator.Core
{
    internal partial class SimulationViewport : UserControl
    {
        private double legendInset;

        public SimulationViewport()
        {
            InitializeComponent();
            SizeChanged += (_, _) => PlaceLegend();
            PlannedTraceLegend.SizeChanged += (_, _) => PlaceLegend();
        }

        // Room kept at the right of the legend, for the view cube.
        internal void SetLegendInset(double inset)
        {
            legendInset = inset;
            PlaceLegend();
        }

        // The legend moves above the torch position where the two do not fit side by side. A fixed room is kept
        // for the position, so the legend does not jump while the coordinates change.
        private void PlaceLegend()
        {
            const double positionRight = 72 + 150;
            bool stacked = positionRight + PlannedTraceLegend.Bounds.Width + legendInset > Bounds.Width;
            PlannedTraceLegend.Margin = new Thickness(0, 0, legendInset, stacked ? 48 : 12);
        }

        internal void SetSceneSurface(SceneSurface surface)
        {
            AutomationProperties.SetAutomationId(surface, "SimulationScene");
            SceneLayout.Children.Insert(1, surface);
        }
    }
}
