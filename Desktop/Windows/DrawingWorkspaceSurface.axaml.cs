using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.Shared.Controls.RulerControl;
using Avalonia.Automation;
using Avalonia.Controls;

namespace SteelsFab.Desktop.Windows
{
    internal sealed partial class DrawingWorkspaceSurface : UserControl
    {
        private bool cam;
        private bool sidePanel;
        private Control? camTools;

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

        internal void SetMode(bool isCam)
        {
            cam = isCam;
            CadDockPanel.IsVisible = !cam;
            CamSurface.IsVisible = CamOverlay.IsVisible = cam;
            UpdateCamPlacement();
        }

        /// <summary>Puts the CAM panel beside the canvas, or under it as a drawer.</summary>
        internal void PlaceCamTools(Control tools, bool beside)
        {
            if (camTools == tools && sidePanel == beside)
            {
                return;
            }

            camTools = tools;
            sidePanel = beside;
            CamTools.Content = null;
            SidePanel.Child = null;
            if (beside)
            {
                SidePanel.Child = tools;
            }
            else
            {
                CamTools.Content = tools;
            }

            UpdateCamPlacement();
        }

        private void UpdateCamPlacement()
        {
            SidePanel.IsVisible = cam && sidePanel;
            CamTools.IsVisible = cam && !sidePanel;
            StatusBar.SetCamTouch(cam && !sidePanel);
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
