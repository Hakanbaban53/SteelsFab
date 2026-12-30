using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.Shared.Controls;
using SteelsFab.CadCam.Shared.Controls.RulerControl;
using Avalonia.Automation;
using Avalonia.Controls;
using System;

namespace SteelsFab.Desktop.Windows
{
    internal sealed partial class DrawingWorkspaceSurface : UserControl
    {
        private bool cam;
        private bool sidePanel;
        private bool emptyJob;
        private Control? camTools;
        private readonly PanelEdge edge;

        public DrawingWorkspaceSurface()
        {
            InitializeComponent();
            edge = new PanelEdge(Root, viewColumn: 0, panelColumn: 1);
            SizeChanged += (_, _) => UpdateCamPlacement();
            CamSurface.SizeChanged += (_, _) => ShowCamOverlay();
            edge.Changed += () =>
            {
                UpdateCamPlacement();
                SidePanelToggled?.Invoke();
            };
        }

        internal event Action? SidePanelToggled;

        /// <summary>Whether the CAM panel stands open beside the canvas.</summary>
        internal bool IsSidePanelOpen => sidePanel && edge.IsOpen;

        internal CamEmptyJob EmptyJob => EmptyJobView;

        internal void ShowEmptyJob(bool empty, bool canAddSheet)
        {
            emptyJob = empty;
            EmptyJobView.AddSheet.IsVisible = canAddSheet;
            ShowCamOverlay();
        }

        internal void DescribeSidePanel(string name)
        {
            edge.Describe(name);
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
            CamSurface.IsVisible = cam;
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
            bool beside = cam && sidePanel;
            edge.IsVisible = beside;
            if (beside)
            {
                edge.Apply(CamWorkspacePanel.SideWidth, Bounds.Width);
            }
            else
            {
                edge.Collapse();
            }

            SidePanel.IsVisible = beside && edge.IsOpen;
            CamTools.IsVisible = cam && !sidePanel;
            // On touch screens the floating canvas tools do the work of the status bar.
            StatusBar.IsVisible = !CamTools.IsVisible;
            ShowCamOverlay();
        }

        // A drawer pulled up leaves too little canvas for the floating tools, which would only be cut off.
        private void ShowCamOverlay()
        {
            EmptyJobView.IsVisible = cam && emptyJob;
            CamOverlay.IsVisible = cam && !emptyJob && (sidePanel || CamSurface.Bounds.Height >= 150);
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
