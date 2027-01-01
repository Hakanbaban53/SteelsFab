using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using SteelsFab.CadCam.Shared.Graphics.Scene3D;

namespace SteelsFab.Simulator.Core
{
    internal partial class SimulationViewport : UserControl
    {
        public SimulationViewport()
        {
            InitializeComponent();
        }

        // Room kept at the right of the legend, for the view cube.
        internal void SetLegendInset(double inset)
        {
            PlannedTraceLegend.Margin = new Thickness(0, 0, inset, 12);
        }

        internal void SetSceneSurface(SceneSurface surface)
        {
            AutomationProperties.SetAutomationId(surface, "SimulationScene");
            surface.TopTools = ViewTools;
            SceneLayout.Children.Insert(0, surface);
        }
    }
}
