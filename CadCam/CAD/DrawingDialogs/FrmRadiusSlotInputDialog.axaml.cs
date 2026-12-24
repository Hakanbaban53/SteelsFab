using SteelsCAM.CadCam.Shared.Core;
using System;
using Avalonia.Controls;
using Avalonia.Input;

namespace SteelsCAM.CadCam.CAD.DrawingDialogs
{
    internal partial class FrmRadiusSlotInputDialog : Window
    {
        private readonly RadiusSlotInput form;

        internal FrmRadiusSlotInputDialog(RadiusSlotInput form)
        {
            InitializeComponent();
            this.form = form;
            Title = form.Title;
            FlowDirection = form.FlowDirection;
            Content = form;
            DialogHelper.ApplyDialogResources(this);
            form.Finished += Close;
        }

        protected override void OnOpened(EventArgs e)
        {
            base.OnOpened(e);
            form.FocusOuterRadius();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.Key == Key.Escape)
            {
                e.Handled = true;
                Close();
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            form.Finished -= Close;
            base.OnClosed(e);
        }
    }
}
