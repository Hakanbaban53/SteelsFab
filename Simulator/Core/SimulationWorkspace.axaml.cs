using SteelsFab.Data;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using SteelsFab.CadCam.Shared.Graphics.Scene3D;

namespace SteelsFab.Simulator.Core
{
    internal partial class SimulationWorkspace : UserControl
    {
        private bool? inspectorOpen;
        private bool drawerExpanded;
        private (double Pointer, double Height)? drawerDrag;

        public SimulationWorkspace()
        {
            InitializeComponent();
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            DialogHelper.ApplyLocalizedResources(this, "standalonesimulation");
            Header.ShareJob.Click += async (_, _) => await ShareCurrentDocument().ConfigureAwait(true);
            SizeChanged += (_, _) => UpdateLayoutForSize();
            PlaybackControls.PanelToggle.Click += (_, _) => ToggleInspector();
            PlaybackControls.DrawerHandle.PointerPressed += DrawerHandle_PointerPressed;
            PlaybackControls.DrawerHandle.PointerMoved += DrawerHandle_PointerMoved;
            PlaybackControls.DrawerHandle.PointerCaptureLost += (_, _) => FinishDrawerDrag();
        }

        internal bool IsCompact { get; private set; }
        internal SimulationController? Controller { get; set; }
        internal SimulationDocument? Document { get; private set; }
        internal event Action<bool>? LayoutModeChanged;
        private Func<string, string, Task>? shareDocument;

        internal void SetShareHandler(Func<string, string, Task>? handler)
        {
            shareDocument = handler;
            Header.ShareJob.IsVisible = handler != null && Document != null;
        }

        public void LoadActivityDocument(string name, string contents)
        {
            LoadActivityDocument(SimulationController.ReadDocument(name, contents));
        }

        internal void LoadActivityDocument(SimulationDocument document)
        {
            Document = document;
            Header.ShareJob.IsVisible = shareDocument != null;
            Viewport.Opacity = 0;
            SimulationController simulation = new(this, document);
            Controller = simulation;
            Loaded += StartSimulation;
            Unloaded += (_, _) => simulation.Dispose();
            KeyDown += simulation.HandleKeyDown;

            void StartSimulation(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            {
                Loaded -= StartSimulation;
                simulation.Start();
                Viewport.Opacity = 1;
            }
        }

        private async Task ShareCurrentDocument()
        {
            if (shareDocument == null || Document == null)
            {
                return;
            }

            Header.ShareJob.IsEnabled = false;
            try
            {
                await shareDocument(Document.Name, Document.Contents).ConfigureAwait(true);
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                Header.JobError.Text = error.Message;
                Header.JobError.IsVisible = true;
            }
            finally
            {
                Header.ShareJob.IsEnabled = true;
            }
        }

        internal bool TryCloseInspector()
        {
            if (!Inspector.IsVisible)
            {
                return false;
            }

            ToggleInspector();
            _ = PlaybackControls.PanelToggle.Focus();
            return true;
        }

        private void UpdateLayoutForSize()
        {
            double width = Bounds.Width;
            double height = Bounds.Height;
            bool wasCompact = IsCompact;
            IsCompact = width < 660;
            bool isOpen = PlaybackControls.IsVisible && (inspectorOpen ?? !IsCompact);
            bool belowViewport = IsCompact && !(height < 480 && width >= 600);
            bool shortWorkspace = height < 420;
            Inspector.IsVisible = isOpen;
            mainGrid.ColumnDefinitions[1].Width = new GridLength(!belowViewport && isOpen ? (IsCompact ? 236 : width < 920 ? 260 : 310) : 0);
            Grid.SetRow(Inspector, belowViewport ? 3 : 1);
            Grid.SetColumn(Inspector, belowViewport ? 0 : 1);
            Grid.SetColumnSpan(Inspector, belowViewport ? 2 : 1);
            Inspector.InspectorFrame.BorderThickness = belowViewport ? default : new Thickness(1, 0, 0, 0);
            Inspector.Height = !belowViewport ? double.NaN : drawerExpanded ? FullDrawerHeight : HalfDrawerHeight;
            PlaybackControls.DrawerHandle.IsVisible = belowViewport && PlaybackControls.IsVisible;
            PlaybackControls.Classes.Set("short", shortWorkspace);
            PlaybackControls.SetLayout(IsCompact);
            Viewport.PlannedTraceLegend.Margin = new Thickness(0, 0, IsCompact ? 12 : ViewportGizmos.CubeSize, 13);
            Header.SetLayout(shortWorkspace);
            object? panelLabel = this.FindResource(isOpen ? "SimHideInspector" : "SimInspector");
            ToolTip.SetTip(PlaybackControls.PanelToggle, panelLabel);
            PlaybackControls.PanelToggle.Classes.Set("active", isOpen);
            Avalonia.Automation.AutomationProperties.SetName(PlaybackControls.PanelToggle, panelLabel as string);
            if (wasCompact != IsCompact)
            {
                LayoutModeChanged?.Invoke(IsCompact);
            }
        }

        private void ToggleInspector()
        {
            inspectorOpen = !Inspector.IsVisible;
            drawerExpanded = false;
            UpdateLayoutForSize();
        }

        private double HalfDrawerHeight => Math.Clamp(Bounds.Height * 0.38, 128, 300);

        private double FullDrawerHeight => Math.Max(HalfDrawerHeight, Bounds.Height - Header.Bounds.Height - PlaybackControls.Bounds.Height);

        private double DrawerHeight => Inspector.IsVisible ? Inspector.Height : 0;

        private void DrawerHandle_PointerPressed(object? sender, PointerPressedEventArgs e)
        {
            if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            {
                return;
            }

            drawerDrag = (e.GetPosition(this).Y, DrawerHeight);
            e.Pointer.Capture(PlaybackControls.DrawerHandle);
            e.Handled = true;
        }

        private void DrawerHandle_PointerMoved(object? sender, PointerEventArgs e)
        {
            if (drawerDrag is not { } drag)
            {
                return;
            }

            double height = Math.Clamp(drag.Height + drag.Pointer - e.GetPosition(this).Y, 0, FullDrawerHeight);
            Inspector.Height = height;
            Inspector.IsVisible = height > 0;
        }

        // Releasing the handle settles the drawer closed, half open or covering the view. A tap opens or closes it.
        private void FinishDrawerDrag()
        {
            if (drawerDrag is not { } drag)
            {
                return;
            }

            drawerDrag = null;
            const double tap = 8, slack = 40;
            double current = DrawerHeight;
            double[] stops = [0, HalfDrawerHeight, FullDrawerHeight];
            double target = Math.Abs(current - drag.Height) < tap ? (drag.Height > 0 ? 0 : stops[1])
                : current > drag.Height ? stops.First(stop => stop >= current - slack)
                : stops.Last(stop => stop <= current + slack);
            inspectorOpen = target > 0;
            drawerExpanded = target > stops[1];
            UpdateLayoutForSize();
        }
    }
}
