using SteelsCAM.CadCam.Shared.Core;
using Avalonia.Controls;
using Avalonia.Input;

namespace SteelsCAM.CadCam.CAM.DrawingDialogs
{
    internal partial class FrmLeadInLeadOutValidationErrorDialog : Window
    {
        private readonly LeadSpacingWarning warning;
        public bool IsOkClicked => warning.Confirmed;

        public FrmLeadInLeadOutValidationErrorDialog()
        {
            InitializeComponent();
            warning = new LeadSpacingWarning();
            DialogHelper.ApplyDialogResources(this);
            Title = warning.Title;
            FlowDirection = warning.FlowDirection;
            Content = warning;
            warning.Finished += Close;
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
