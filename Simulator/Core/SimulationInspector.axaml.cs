using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace SteelsCAM.Simulator.Core
{
    internal partial class SimulationInspector : UserControl
    {
        public SimulationInspector()
        {
            InitializeComponent();
            RawCommandView.IsCheckedChanged += CommandView_Checked;
            ContourList.AddHandler(PointerReleasedEvent, ContourItem_Click, RoutingStrategies.Tunnel);
            ContourList.AddHandler(KeyDownEvent, ContourList_KeyDown, RoutingStrategies.Tunnel);
            txtCurrentCuttingSpeed.AddHandler(TextInputEvent, CuttingSpeed_TextInput, RoutingStrategies.Tunnel);
        }

        internal event Action<SimulationContour>? ContourRequested;

        private void CommandView_Checked(object? sender, RoutedEventArgs e)
        {
            bool showLines = RawCommandView.IsChecked == true;
            ContourList.IsVisible = !showLines;
            CommandCount.IsVisible = machineCodePreview.IsVisible = showLines;
            if (showLines)
            {
                machineCodePreview.ScrollToSelection();
            }
            else if (ContourList.SelectedItem != null)
            {
                ContourList.ScrollIntoView(ContourList.SelectedItem);
            }
        }

        private void ContourItem_Click(object? sender, PointerReleasedEventArgs e)
        {
            if (e.InitialPressMouseButton == MouseButton.Left && e.Source is Control source &&
                (source as ListBoxItem ?? source.FindAncestorOfType<ListBoxItem>())?.Content is SimulationContour contour)
            {
                ContourRequested?.Invoke(contour);
            }
        }

        private void ContourList_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && ContourList.SelectedItem is SimulationContour contour)
            {
                ContourRequested?.Invoke(contour);
                e.Handled = true;
            }
        }

        private void CuttingSpeed_TextInput(object? sender, TextInputEventArgs e)
        {
            if (string.IsNullOrEmpty(e.Text))
            {
                return;
            }

            TextBox input = txtCurrentCuttingSpeed;
            int start = Math.Min(input.SelectionStart, input.SelectionEnd);
            int length = Math.Abs(input.SelectionStart - input.SelectionEnd);
            string text = (input.Text ?? "").Remove(start, length).Insert(start, e.Text);
            if (text != CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator)
            {
                e.Handled = !double.TryParse(text, out double speed) || !double.IsFinite(speed) || speed < 0;
            }
        }
    }

    internal sealed class SimulationContour
    {
        public required string Number { get; init; }
        public required string Title { get; init; }
        public required string Lines { get; init; }
        public int Index { get; init; }
    }
}
