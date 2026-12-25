using SteelsFab.CadCam.Shared.Core;
using System;
using System.Diagnostics;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class EditPartQuantityForm : UserControl
    {
        internal bool IsCancel { get; private set; } = true;
        private readonly IPartInfo? editedPart;
        internal IPartInfo PartInfo => editedPart ?? throw new UnreachableException("PartInfo has no value.");
        internal event Action? Finished;

        public EditPartQuantityForm()
        {
            InitializeComponent();
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        }

        public EditPartQuantityForm(IPartInfo partInfo) : this()
        {
            editedPart = partInfo;
            DataContext = partInfo;
            ArgumentNullException.ThrowIfNull(partInfo);
            txtQuantity.Text = partInfo.TotalParts.ToString(CultureInfo.CurrentCulture);
            rbtnInclude.IsChecked = !partInfo.Exclude;
            rbtnExclude.IsChecked = partInfo.Exclude;
            btnOk.IsEnabled = true;
            DialogHelper.ApplyLocalizedResources(this, "frmeditpartquantitydialog");
        }

        internal void UseTouchLayout()
        {
            Classes.Add("touch");
        }

        internal void SetSideActions(bool useSideActions)
        {
            Classes.Set("side-actions", useSideActions);
        }

        internal void FocusQuantity()
        {
            _ = txtQuantity.Focus();
        }

        private void OnOkClick(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtQuantity.Text, out int quantity))
            {
                ShowQuantityError("INVALID_PROPERTY_VALUE_MESSAGE");
                return;
            }
            if (quantity < PartInfo.NestedParts)
            {
                ShowQuantityError("EditManualQuantity");
                return;
            }

            PartInfo.TotalParts = quantity;
            PartInfo.Exclude = rbtnExclude.IsChecked == true;
            IsCancel = false;
            Finished?.Invoke();
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            Finished?.Invoke();
        }

        private void Quantity_GotFocus(object sender, RoutedEventArgs e)
        {
            txtQuantity.SelectAll();
        }

        private void Quantity_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtQuantity.Text))
            {
                txtQuantity.Text = "0";
            }
        }

        private void Quantity_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (QuantityError != null)
            {
                QuantityError.IsVisible = false;
                txtQuantity.Classes.Set("invalid", false);
                QuantityError.Text = string.Empty;
            }
        }

        private void ShowQuantityError(string key)
        {
            QuantityError.Text = CommonFunction.GetUIMessage(key);
            QuantityError.IsVisible = true;
            txtQuantity.Classes.Set("invalid", true);
            _ = txtQuantity.Focus();
            txtQuantity.SelectAll();
        }
    }
}
