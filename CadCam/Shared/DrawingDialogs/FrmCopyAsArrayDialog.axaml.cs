using SteelsCAM.CadCam.Shared.Core;
using System;
using Avalonia.Controls;
using Avalonia.Input;
using SteelsCAM.CadCam.CAD.Commands;

namespace SteelsCAM.CadCam.Shared.DrawingDialogs
{
    internal partial class FrmCopyAsArrayDialog : Window
    {
        private readonly CopyArrayInput form;

        public bool IsOkClicked => form.Accepted;

        public FrmCopyAsArrayDialog() : this(new CopyAsArrayByOptionCadInputParam())
        {
        }

        public FrmCopyAsArrayDialog(CopyAsArrayByOptionCadInputParam parameters) : this(new CopyArrayInput(parameters))
        {
        }

        internal FrmCopyAsArrayDialog(CopyArrayInput form)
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
            form.FocusFirstValue();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            ArgumentNullException.ThrowIfNull(e);
            if (e.Key == Key.Escape)
            {
                e.Handled = true;
                Close();
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            form.Finished -= Close;
            Content = null;
            base.OnClosed(e);
        }
    }
}
