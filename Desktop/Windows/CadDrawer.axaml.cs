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
    /// The drawer under the CAD drawing on a phone: the values of the selection or the parts of the drawing. It closes down to
    /// the row that sends the drawing to CAM, as the CAM drawer closes down to Export.
    /// </summary>
    internal sealed partial class CadDrawer : UserControl
    {
        /// <summary>Below this height an open drawer leaves its footer out, so the values fit above the keyboard.</summary>
        private const double ShortHeight = 420;

        private double available = 600;
        private int openSteps;
        private bool openedForTool;
        private IDisposable? toolChanges;

        public CadDrawer()
        {
            InitializeComponent();
            _ = new DrawerDrag(DrawerHandle, () => DrawerHeight, SetDrawerHeight, () => [0, HalfHeight, FullHeight], Settle);
        }

        private double HalfHeight => Math.Min(FullHeight, Math.Clamp(available * 0.35, 140, 380));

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

        /// <param name="height">The height of the workspace that the drawer may cover.</param>
        internal void SetAvailable(double height)
        {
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

        internal bool IsOpen => Body.IsVisible;

        internal void Open()
        {
            if (openSteps == 0)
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
            bool open = height > 0;
            Body.Height = height;
            Body.IsVisible = open;
            FooterFrame.IsVisible = !open || available >= ShortHeight;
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
            if (running && openSteps == 0)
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
