using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class PropertyGridWindow : Window
    {
        internal DrawingProperties Form { get; }
        public UcDrawingPropertyInputControlBase? CurrentControl => Form.CurrentControl;
        public bool IsHidden { get => Form.IsHidden; set => Form.IsHidden = value; }

        public PropertyGridWindow() : this(null, null)
        {
        }

        public PropertyGridWindow(CadCanvas? canvas, IEnumerable<IDrawObject>? selection)
        {
            InitializeComponent();
            DialogHelper.ApplyDialogResources(this, "frmpropertydialogv2");
            Form = canvas is null ? new DrawingProperties() : new DrawingProperties(canvas, selection ?? []);
            FlowDirection = Form.FlowDirection;
            Content = Form;
            KeyboardNavigation.SetTabNavigation(this, KeyboardNavigationMode.Cycle);
            Form.ShowNative = ShowNative;
            Form.SelectPoint = Hide;
            Form.Finished += Close;
            Closed += (_, _) => Form.ReleasePointSelection();
            Activated += (_, _) => IsHidden = false;
        }

        internal bool ShowModal()
        {
            return Form.ShowModal();
        }

        private bool ShowNative()
        {
            if (ApplicationExtensions.BaseOwner is not { IsVisible: true } owner)
            {
                return false;
            }

            DialogHelper.ShowOwnedAvaloniaDialog(owner, this, allowHide: true);
            return Form.Accepted;
        }

        protected override void OnOpened(EventArgs e)
        {
            base.OnOpened(e);
            Form.Init();
            Control? focusTarget = Form.TakePointSelectionButton();
            Dispatcher.UIThread.Post(() =>
            {
                if (!IsVisible)
                {
                    return;
                }

                Activate();
                if (focusTarget != null && GetTopLevel(focusTarget) == this)
                {
                    _ = focusTarget.Focus(NavigationMethod.Tab);
                }
            }, DispatcherPriority.Input);
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                e.Handled = true;
                Close();
            }
        }

        public void UpdateAllSelectedItems()
        {
            Form.UpdateAllSelectedItems();
        }
    }
}
