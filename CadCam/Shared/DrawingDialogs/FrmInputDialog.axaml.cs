using SteelsFab.CadCam.Shared.Core;
using System;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class FrmInputDialog : Window
    {
        public bool IsOkClicked { get; private set; }

        public object? SelectedObject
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

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void OnApplyClick(object sender, RoutedEventArgs e)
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
