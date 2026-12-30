using SteelsFab.CadCam.Shared.Core;
using System;
using System.Diagnostics;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.Localization;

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
            PlacedCount.Text = string.Format(CultureInfo.CurrentCulture, LocalizedText.GetRequired("Cam.PlacedCount"),
                partInfo.NestedParts, partInfo.TotalParts);
            PartPreview.Source = UcPartInfo.RenderPart(partInfo, (int)PartPreview.Width, (int)PartPreview.Height);
            if (PartPreview.Source == null)
            {
                PartPreviewFrame.IsVisible = false;
            }

            DetachedFromVisualTree += (_, _) =>
            {
                Bitmap? preview = PartPreview.Source as Bitmap;
                PartPreview.Source = null;
                preview?.Dispose();
            };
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

        private void Fewer_Click(object sender, RoutedEventArgs e)
        {
            Step(-1);
        }

        private void More_Click(object sender, RoutedEventArgs e)
        {
            Step(1);
        }

        /// <summary>Changes the quantity by one, without going below the parts that are already placed.</summary>
        private void Step(int change)
        {
            int current = int.TryParse(txtQuantity.Text, out int typed) ? typed : 0;
            int next = (int)Math.Clamp((long)current + change, PartInfo.NestedParts, int.MaxValue);
            txtQuantity.Text = next.ToString(CultureInfo.CurrentCulture);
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

            if (Fewer != null && editedPart != null)
            {
                Fewer.IsEnabled = int.TryParse(txtQuantity.Text, out int quantity) && quantity > editedPart.NestedParts;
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
