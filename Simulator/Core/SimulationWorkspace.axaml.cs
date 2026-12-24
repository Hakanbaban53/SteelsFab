using SteelsCAM.Data;
using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Globalization;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using SteelsCAM.CadCam.Shared.Graphics.Scene3D;

namespace SteelsCAM.Simulator.Core
{
    internal partial class SimulationWorkspace : UserControl
    {
        private bool? inspectorOpen;

        public SimulationWorkspace()
        {
            InitializeComponent();
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            DialogHelper.ApplyLocalizedResources(this, "standalonesimulation");
            Header.ShareJob.Click += async (_, _) => await ShareCurrentDocument().ConfigureAwait(true);
            SizeChanged += (_, _) => UpdateLayoutForSize();
            PlaybackControls.PanelToggle.Click += (_, _) => ToggleInspector();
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
            mainGrid.RowDefinitions[3].Height = new GridLength(belowViewport && isOpen ? Math.Min(235, Math.Max(128, height * 0.34)) : 0);
            Grid.SetRow(Inspector, belowViewport ? 3 : 1);
            Grid.SetColumn(Inspector, belowViewport ? 0 : 1);
            Grid.SetColumnSpan(Inspector, belowViewport ? 2 : 1);
            Inspector.InspectorFrame.BorderThickness = belowViewport ? new Thickness(0, 1, 0, 0) : new Thickness(1, 0, 0, 0);
            PlaybackControls.Classes.Set("compact", IsCompact);
            PlaybackControls.Classes.Set("short", shortWorkspace);
            PlaybackControls.PlaybackStatus.IsVisible = !IsCompact;
            Viewport.PlannedTraceLegend.Margin = new Thickness(0, 0, IsCompact ? 12 : ViewportGizmos.CubeSize, 13);
            Header.SetLayout(width < 700, shortWorkspace);
            PlaybackControls.PanelToggle.Content = this.FindResource(isOpen ? "SimHideInspector" : "SimInspector");
            if (wasCompact != IsCompact)
            {
                LayoutModeChanged?.Invoke(IsCompact);
            }
        }

        private void ToggleInspector()
        {
            inspectorOpen = !Inspector.IsVisible;
            UpdateLayoutForSize();
        }
    }
}
