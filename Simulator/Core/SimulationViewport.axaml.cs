using Avalonia.Automation;
using Avalonia.Controls;
using SteelsCAM.CadCam.Shared.Graphics.Scene3D;

namespace SteelsCAM.Simulator.Core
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
