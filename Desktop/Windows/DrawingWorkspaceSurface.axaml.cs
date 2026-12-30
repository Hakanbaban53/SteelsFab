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
        private readonly PanelEdge cadEdge;
        private CadCanvasControl? cadCanvas;
        private bool cadBeside;
        private double cadPanelWidth;
        private bool cadTouch;

        public DrawingWorkspaceSurface()
        {
            InitializeComponent();
            edge = new PanelEdge(Root, viewColumn: 0, panelColumn: 1);
            cadEdge = new PanelEdge(Root, viewColumn: 0, panelColumn: 1);
            cadEdge.Changed += UpdateCamPlacement;
            UpdateCamPlacement();
            SizeChanged += (_, _) => UpdateCamPlacement();
            CamSurface.SizeChanged += (_, _) => ShowCamOverlay();
            CadSurface.SizeChanged += (_, _) => ShowCadTouchTools();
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

        internal void DescribeCadPanel(string name)
        {
            cadEdge.Describe(name);
        }

        /// <summary>Puts the CAD panel beside the drawing, or takes it away where there is no room.</summary>
        /// <param name="beside">Whether the panel stands beside the drawing instead of under it.</param>
        /// <param name="width">The width of a panel beside the drawing.</param>
        /// <param name="touch">Whether fingers use a panel beside the drawing; a drawer below it always is for touch.</param>
        internal void PlaceCadPanel(bool beside, double width, bool touch = false)
        {
            touch |= !beside;
            if (cadBeside == beside && cadPanelWidth == width && cadTouch == touch)
            {
                return;
            }

            cadTouch = touch;

            cadBeside = beside;
            cadPanelWidth = width;
            UpdateCamPlacement();
        }

        internal void SetSurfaces(CadCanvasControl cad, CamCanvasControl cam,
            RulerControl horizontalRuler, RulerControl verticalRuler)
        {
            AutomationProperties.SetAutomationId(cad, "cadCanvasDx");
            AutomationProperties.SetAutomationId(cam, "camCanvasDx");
            CadSurface.Content = cad;
            cadCanvas = cad;
            CadDrawer.Panel = cad.SidePanel;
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
            bool cadPanel = !cam && cadBeside;
            edge.IsVisible = beside;
            cadEdge.IsVisible = cadPanel;
            if (beside)
            {
                edge.Apply(CamWorkspacePanel.SideWidth, Bounds.Width);
            }
            else if (cadPanel)
            {
                cadEdge.Apply(cadPanelWidth, Bounds.Width);
            }
            else
            {
                edge.Collapse();
            }

            SidePanel.IsVisible = beside && edge.IsOpen;
            CadSidePanel.IsVisible = cadPanel && cadEdge.IsOpen;
            // One panel, moved rather than copied: selection, tool values and parts keep the same state. Closing it beside
            // the drawing still floats its values.
            Border place = cadBeside ? CadSidePanel : CadTools;
            if (CadDrawer.Parent != place)
            {
                CadSidePanel.Child = CadTools.Child = null;
                place.Child = CadDrawer;
            }

            CadTools.IsVisible = !cam && !cadBeside;
            CadDrawer.SetLayout(cadBeside, cadTouch, Bounds.Height);
            if (cadCanvas is { } cad)
            {
                cad.SidePanel.IsTouch = cadTouch;
                cad.DockInspector(!cadBeside || cadEdge.IsOpen, !cadBeside);
            }
            ShowCadTouchTools();
            CamTools.IsVisible = cam && !sidePanel;
            // On touch screens the floating canvas tools do the work of the status bar.
            StatusBar.IsVisible = !CamTools.IsVisible && (cam || !cadTouch);
            ShowCamOverlay();
        }

        // Values being typed above the keyboard leave no room for the floating tools either.
        private void ShowCadTouchTools()
        {
            CadTouchTools.IsCompact = CadDrawer.IsOpen;
            CadTouchTools.HasValuesButton = !cadBeside;
            CadTouchTools.IsVisible = !cam && cadTouch && CadSurface.Bounds.Height >= 150;
            // A phone has no room for the pointer's place beside the values that are typed.
            CadCoordinates.IsVisible = CadTouchTools.IsVisible && CadSurface.Bounds.Width >= 560;
        }

        internal void ShowCadCoordinates(string x, string y, string unit)
        {
            CadCoordinatesText.Text = $"X {x}   Y {y}   {unit}";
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
