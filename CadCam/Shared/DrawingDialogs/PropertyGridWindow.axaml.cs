using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class PropertyGridWindow : Window
    {
        public const string All = DrawingProperties.All;

        internal DrawingProperties Form { get; }
        public IEnumerable<IDrawObject> SelectedIDrawObjects { get => Form.SelectedIDrawObjects; set => Form.SelectedIDrawObjects = value; }
        public Dictionary<string, DrawingItem>? SelectedDrawingItem { get => Form.SelectedDrawingItem; set => Form.SelectedDrawingItem = value; }
        public ObservableCollection<KeyValuePair<string, DrawingItem>> UpdateDrawingItems => Form.UpdateDrawingItems;
        public CommonCanvas CurrentCanvas { get => Form.CurrentCanvas; set => Form.CurrentCanvas = value; }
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
            Control focusTarget = Form.TakePointSelectionButton();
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
        public bool IsValid()
        {
            return Form.IsValid();
        }

        public void UpdateAllSelectedItems()
        {
            Form.UpdateAllSelectedItems();
        }
    }
}
