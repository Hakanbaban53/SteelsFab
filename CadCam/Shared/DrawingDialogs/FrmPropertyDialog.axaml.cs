using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using System;
using Avalonia.Controls;
using Avalonia.Input;
using SteelsCAM.Localization;

namespace SteelsCAM.CadCam.Shared.DrawingDialogs
{
    internal partial class FrmPropertyDialog : Window
    {
        private readonly UcDrawingPropertyInputControlBase? input;

        public FrmPropertyDialog()
        {
            InitializeComponent();
            DialogHelper.ApplyDialogResources(this);
            Title = LocalizedText.Get("Common.Properties");
        }

        public FrmPropertyDialog(UcDrawingPropertyInputControlBase? input) : this()
        {
            this.input = input;
            if (input != null)
            {
                input.CompletionRequested += Complete;
            }
        }

        internal bool Accepted { get; private set; }

        private void Complete(bool accepted)
        {
            Accepted = accepted;
            Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            if (input != null)
            {
                input.CompletionRequested -= Complete;
            }

            base.OnClosed(e);
        }

        private void Window_Loaded(object sender, EventArgs e)
        {
            inputHost.Content = input;
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                e.Handled = true;
                Close();
            }
        }
    }
}
