using System;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class FrmInputDialog : Window
    {
        public bool IsOkClicked { get; private set; }

        public object SelectedObject
        {
            get => PropInputDialog.SelectedObject;
            set => PropInputDialog.SelectedObject = value;
        }

        public FrmInputDialog() : this(false)
        {
        }

        public FrmInputDialog(bool useApplyButton)
        {
            InitializeComponent();
            DialogHelper.ApplyDialogResources(this, "frminputdialog");
            btnOK.IsVisible = btnOK.IsDefault = !useApplyButton;
            btnApply.IsVisible = btnApply.IsDefault = useApplyButton;
        }

        public bool ShowModal()
        {
            DialogHelper.ShowAvaloniaDialog(null, this);
            return IsOkClicked;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void btnApply_Click(object sender, RoutedEventArgs e)
        {
            if (!PropInputDialog.TryCommit())
            {
                return;
            }

            IsOkClicked = true;
            Close();
        }

        private void Window_Loaded(object sender, EventArgs e)
        {
            PropInputDialog.FocusFirstEditor();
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
