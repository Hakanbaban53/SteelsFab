using SteelsCAM.CadCam.CAD.Canvases;
using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.Shared.Controls.RulerControl;
using Avalonia.Automation;
using Avalonia.Controls;

namespace SteelsCAM.Desktop.Windows
{
    internal sealed partial class DrawingWorkspaceSurface : UserControl
    {
        public DrawingWorkspaceSurface()
        {
            InitializeComponent();
        }

        internal void SetSurfaces(CadCanvasControl cad, CamCanvasControl cam,
            RulerControl horizontalRuler, RulerControl verticalRuler)
        {
            AutomationProperties.SetAutomationId(cad, "cadCanvasDx");
            AutomationProperties.SetAutomationId(cam, "camCanvasDx");
            CadSurface.Content = cad;
            CamSurface.Content = cam;
            HorizontalRuler.Content = horizontalRuler;
            VerticalRuler.Content = verticalRuler;
        }

        internal void SetMode(bool cam)
        {
            CadDockPanel.IsVisible = !cam;
            CamSurface.IsVisible = cam;
            CamTools.IsVisible = cam;
        }

        internal void SetRulerSize(double size)
        {
            HorizontalRuler.Height = size;
            VerticalRuler.Width = size;
        }

        internal void SetRulersVisible(bool visible)
        {
            HorizontalRuler.IsVisible = visible;
            VerticalRuler.IsVisible = visible;
        }
    }
}
