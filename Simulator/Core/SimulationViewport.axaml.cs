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

        internal void SetSceneSurface(SceneSurface surface)
        {
            AutomationProperties.SetAutomationId(surface, "SimulationScene");
            SceneLayout.Children.Insert(1, surface);
        }
    }
}
