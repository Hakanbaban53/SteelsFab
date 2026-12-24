using SteelsCAM.CadCam.Shared.Core;
using System;
using Avalonia.Controls;

namespace SteelsCAM.CadCam.CAM.DrawingDialogs
{
    internal partial class FrmBevelInputDialogWithPriview : Window
    {
        private readonly BevelInputWithPreview form;

        internal FrmBevelInputDialogWithPriview(BevelInputWithPreview form)
        {
            InitializeComponent();
            this.form = form;
            Title = form.Title;
            FlowDirection = form.FlowDirection;
            Content = form;
            DialogHelper.ApplyDialogResources(this);
            form.Finished += Close;
        }

        protected override void OnClosing(WindowClosingEventArgs e)
        {
            e.Cancel = !form.TryClose();
            base.OnClosing(e);
        }

        protected override void OnClosed(EventArgs e)
        {
            form.Finished -= Close;
            base.OnClosed(e);
        }
    }
}
