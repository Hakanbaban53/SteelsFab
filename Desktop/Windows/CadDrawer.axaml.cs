using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.Shared.Controls;
using SteelsFab.Localization;

namespace SteelsFab.Desktop.Windows
{
    /// <summary>
    /// The CAD panel with the values of the selection or the parts of the drawing. It stands beside a wide drawing, and is a
    /// drawer under a narrow one that closes down to the row that sends the drawing to CAM.
    /// </summary>
    internal sealed partial class CadDrawer : UserControl
    {
        /// <summary>Below this height an open drawer leaves its footer out, so the values fit above the keyboard.</summary>
        private const double ShortHeight = 420;

        private double available = 600;
        private int openSteps;
        private bool side;
        private bool touch = true;
        private bool openedForTool;
        private IDisposable? toolChanges;

        public CadDrawer()
        {
            InitializeComponent();
            _ = new DrawerDrag(DrawerHandle, () => DrawerHeight, SetDrawerHeight, () => [0, HalfHeight, FullHeight], Settle);
        }

        private double HalfHeight => Math.Min(FullHeight, Math.Clamp(available * 0.35, 140, 300));

        // Dragged all the way up, the drawer covers the drawing: the handle and the footer take the rest of the height.
        private double FullHeight
        {
            get
            {
                double rest = DrawerHandle.Height;
                if (available >= ShortHeight)
                {
                    FooterFrame.Measure(Size.Infinity);
                    rest += FooterFrame.DesiredSize.Height;
                }

                return Math.Max(0, available - rest);
            }
        }

        private double DrawerHeight => Body.IsVisible ? Body.Height : 0;

        internal CadSidePanel? Panel
        {
            get => Body.Child as CadSidePanel;
            set
            {
                toolChanges?.Dispose();
                Body.Child = value;
                toolChanges = value?.Tool.GetObservable(Decorator.ChildProperty).Subscribe(new ToolObserver(this));
            }
        }

        /// <param name="sidePanel">Whether the panel stands beside the drawing instead of under it.</param>
        /// <param name="forTouch">Whether fingers use it: it then ends with the button that sends the drawing to CAM.</param>
        /// <param name="height">The height of the workspace that the drawer may cover.</param>
        internal void SetLayout(bool sidePanel, bool forTouch, double height)
        {
            if (side != sidePanel || touch != forTouch)
            {
                side = sidePanel;
                touch = forTouch;
                Root.RowDefinitions[1].Height = side ? GridLength.Star : GridLength.Auto;
                DrawerHandle.IsVisible = !side;
                SetDrawerHeight(StepHeight());
            }

            if (height > 0 && height != available)
            {
                available = height;
                SetDrawerHeight(StepHeight());
                // The keyboard takes height while a value is typed: that value stays in sight.
                if (Body.IsKeyboardFocusWithin && TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement() is Control input)
                {
                    Dispatcher.UIThread.Post(input.BringIntoView, DispatcherPriority.Background);
                }
            }
        }

        internal bool IsOpen => !side && Body.IsVisible;

        internal void Open()
        {
            if (!side && openSteps == 0)
            {
                Settle(HalfHeight);
            }
        }

        /// <summary>A correction of a CAM part ends here as well, with its own two answers.</summary>
        internal void ShowCorrection(bool active)
        {
            Send.IsVisible = !active;
            ApplyCorrection.IsVisible = CancelCorrection.IsVisible = active;
        }

        /// <summary>With a selection only that goes to CAM, and the button says so.</summary>
        internal void ShowContents(bool drawing, bool selection)
        {
            Send.IsEnabled = drawing;
            SendCaption.Text = LocalizedText.GetRequired(selection ? "Workspace.SendSelectionToCam" : "Workspace.SendToCam");
        }

        internal void RefreshResources()
        {
            ApplyCorrection.Content = LocalizedText.GetRequired("Workspace.ApplyCorrection");
            CancelCorrection.Content = LocalizedText.GetRequired("Workspace.CancelCorrection");
        }

        private double StepHeight()
        {
            return openSteps switch { 2 => FullHeight, 1 => HalfHeight, _ => 0 };
        }

        private void SetDrawerHeight(double height)
        {
            bool open = side || height > 0;
            Body.Height = side ? double.NaN : height;
            Body.IsVisible = open;
            FooterFrame.IsVisible = touch && (!open || available >= ShortHeight);
            FooterFrame.BorderThickness = new Thickness(0, open ? 1 : 0, 0, 0);
        }

        private void Settle(double height)
        {
            openedForTool = false;
            openSteps = height <= 0 ? 0 : height > HalfHeight ? 2 : 1;
            SetDrawerHeight(height);
            Panel?.Refresh();
        }

        // A tool that asks for values brings them up, and takes the drawer down again when it ends.
        private void FollowTool(bool running)
        {
            if (running && !side && openSteps == 0)
            {
                Open();
                openedForTool = true;
            }
            else if (!running && openedForTool)
            {
                Settle(0);
            }
        }

        private sealed class ToolObserver(CadDrawer drawer) : IObserver<Control?>
        {
            public void OnNext(Control? value)
            {
                drawer.FollowTool(value != null);
            }

            public void OnCompleted()
            {
            }

            public void OnError(Exception error)
            {
            }
        }
    }
}
