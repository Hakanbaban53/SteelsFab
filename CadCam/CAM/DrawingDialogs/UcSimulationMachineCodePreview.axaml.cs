using System;
using System.Diagnostics.CodeAnalysis;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class UcSimulationMachineCodePreview : UserControl
    {
        private int currentLineIndex = -1;

        // The grid finds these properties by name to edit and sort. Native AOT removes them unless they are listed here.
        [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(MachineCode))]
        public UcSimulationMachineCodePreview()
        {
            InitializeComponent();
            DataContext = new SimulationMachineCodePreviewViewModel();
            dgvMain.AddHandler(PointerReleasedEvent, RawCommand_Click, RoutingStrategies.Tunnel);
            dgvMain.AddHandler(KeyDownEvent, RawCommand_KeyDown, RoutingStrategies.Tunnel);
            // A selection made while the grid is off screen is lost, so it is applied again when the grid comes back.
            dgvMain.Loaded += (_, _) => CurrentLineIndex = currentLineIndex;
        }

        public event Action<int>? LineRequested;

        public int CurrentLineIndex
        {
            get => dgvMain.SelectedIndex;
            set
            {
                currentLineIndex = value;
                dgvMain.SelectedIndex = value;
                ScrollToSelection();
            }
        }

        public void ScrollToSelection()
        {
            if (dgvMain.IsEffectivelyVisible && dgvMain.SelectedItem != null)
            {
                dgvMain.ScrollIntoView(dgvMain.SelectedItem, null);
            }
        }

        private void OnDgvMainSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ScrollToSelection();
        }

        private void OnDgvMainLoadingRow(object sender, DataGridRowEventArgs e)
        {
            e.Row.Classes.Set("alternate", e.Row.Index % 2 == 1);
        }

        private void RawCommand_Click(object? sender, PointerReleasedEventArgs e)
        {
            if (e.InitialPressMouseButton == MouseButton.Left && e.Source is Control source &&
                (source as DataGridRow ?? source.FindAncestorOfType<DataGridRow>())?.DataContext is MachineCode code)
            {
                LineRequested?.Invoke(code.LineNumber);
            }
        }

        private void RawCommand_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && dgvMain.SelectedItem is MachineCode code)
            {
                LineRequested?.Invoke(code.LineNumber);
                e.Handled = true;
            }
        }
    }
}
