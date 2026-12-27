using System;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace SteelsFab.Desktop.Windows
{
    internal partial class DrawingStatusBar : UserControl
    {
        private const double SingleRowHeight = 34;
        private bool commandCanCancel;
        private Action? repeatAction;
        internal event EventHandler? CancelRequested;
        internal event EventHandler? SnapToggleRequested;
        internal event EventHandler? OrthogonalToggleRequested;
        internal event EventHandler? TrackingToggleRequested;

        private void CancelCommand_Click(object? sender, RoutedEventArgs e)
        {
            CancelRequested?.Invoke(this, EventArgs.Empty);
        }

        private void RepeatCommand_Click(object? sender, RoutedEventArgs e)
        {
            repeatAction?.Invoke();
        }

        public DrawingStatusBar()
        {
            InitializeComponent();
            gridStatusBar.RowDefinitions[0].MinHeight = SingleRowHeight;
            snapMode.PointerPressed += (_, e) =>
            {
                SnapToggleRequested?.Invoke(this, EventArgs.Empty);
                e.Handled = true;
            };
            snapMode.KeyDown += (_, e) => ActivateModeOnKey(e, SnapToggleRequested!);
            orthogonalMode.PointerPressed += (_, e) =>
            {
                OrthogonalToggleRequested?.Invoke(this, EventArgs.Empty);
                e.Handled = true;
            };
            orthogonalMode.KeyDown += (_, e) => ActivateModeOnKey(e, OrthogonalToggleRequested!);
            trackingMode.PointerPressed += (_, e) =>
            {
                TrackingToggleRequested?.Invoke(this, EventArgs.Empty);
                e.Handled = true;
            };
            trackingMode.KeyDown += (_, e) => ActivateModeOnKey(e, TrackingToggleRequested!);
        }

        private void ActivateModeOnKey(KeyEventArgs e, EventHandler handler)
        {
            if (e.Key is not (Key.Enter or Key.Space))
            {
                return;
            }

            handler?.Invoke(this, EventArgs.Empty);
            e.Handled = true;
        }

        internal void ConnectZoomButtons(Action zoomWindow, Action fitToWindow, Action zoomOut, Action zoomIn)
        {
            stbtnZoomWindow.Click += (_, _) => zoomWindow();
            stbtnFitToWindow.Click += (_, _) => fitToWindow();
            btnZoomWindowZoomOut.Click += (_, _) => zoomOut();
            btnZoomWindowZoomIn.Click += (_, _) => zoomIn();
        }

        internal void SetResponsive(bool compact, bool narrow)
        {
            Classes.Set("compact", compact);
            Classes.Set("narrow", narrow);
            UpdateRowHeight();
            btnCancelCommand.IsVisible = commandCanCancel;
        }

        /// <summary>Leaves only the messages and command buttons, for CAM on touch screens.</summary>
        internal void SetCamTouch(bool touch)
        {
            Classes.Set("cam-touch", touch);
            UpdateRowHeight();
        }

        private void UpdateRowHeight()
        {
            gridStatusBar.RowDefinitions[0].MinHeight = Classes.Contains("narrow") || Classes.Contains("cam-touch") ? 0 : SingleRowHeight;
        }

        internal void SetCommandCancellation(bool canCancel)
        {
            commandCanCancel = canCancel;
            btnCancelCommand.IsVisible = canCancel;
        }

        internal void SetRepeatAction(string label, Action action)
        {
            repeatAction = action;
            btnRepeatCommand.IsVisible = action != null;
            if (action == null || string.IsNullOrWhiteSpace(label))
            {
                return;
            }

            ToolTip.SetTip(btnRepeatCommand, label);
            AutomationProperties.SetName(btnRepeatCommand, label);
        }

        internal void SetInteractionModes(bool snapEnabled, bool orthogonalEnabled, bool trackingEnabled)
        {
            snapMode.Classes.Set("active", snapEnabled);
            orthogonalMode.Classes.Set("active", orthogonalEnabled);
            trackingMode.Classes.Set("active", trackingEnabled);
        }

        internal void SetCoordinates(string x, string y, string unit)
        {
            lblCanvasCordX.Text = x;
            lblCanvasCordY.Text = y;
            CanvasCoordinateUnit.Text = unit;
        }

        internal void SetZoomText(string text)
        {
            CanvasZoomReadout.Text = text;
        }

        internal void SetOperationStatus(string text)
        {
            if (lblOperationStatus.Text == text)
            {
                return;
            }

            lblOperationStatus.Text = text;
            lblOperationStatus.IsVisible = !string.IsNullOrEmpty(text);
        }
    }
}
