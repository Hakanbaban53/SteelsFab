using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Command;

namespace SteelsCAM.CadCam.DrawingDialogs;

public partial class EditPartQuantityForm : UserControl
{
	internal bool IsCancel { get; private set; } = true;
	internal IPartInfo PartInfo { get; }
	internal event Action Finished;

	public EditPartQuantityForm() => InitializeComponent();

	public EditPartQuantityForm(IPartInfo partInfo) : this()
	{
		PartInfo = partInfo;
		DataContext = partInfo;
		txtQuantity.Text = partInfo.TotalParts.ToString(CultureInfo.CurrentCulture);
		rbtnInclude.IsChecked = !partInfo.Exclude;
		rbtnExclude.IsChecked = partInfo.Exclude;
		btnOk.IsEnabled = true;
		DialogHelper.ApplyLocalizedResources(this, "frmeditpartquantitydialog");
	}

	internal void UseTouchLayout() => Classes.Add("touch");
	internal void FocusQuantity() => txtQuantity.Focus();

	private void btnOk_Click(object sender, RoutedEventArgs e)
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

	private void btnCancel_Click(object sender, RoutedEventArgs e) => Finished?.Invoke();

	private void Quantity_GotFocus(object sender, RoutedEventArgs e) => txtQuantity.SelectAll();

	private void Quantity_LostFocus(object sender, RoutedEventArgs e)
	{
		if (string.IsNullOrEmpty(txtQuantity.Text))
			txtQuantity.Text = "0";
	}

	private void Quantity_TextInput(object sender, TextInputEventArgs e)
	{
		var text = txtQuantity.Text ?? string.Empty;
		int start = Math.Min(txtQuantity.SelectionStart, txtQuantity.SelectionEnd);
		int length = Math.Abs(txtQuantity.SelectionStart - txtQuantity.SelectionEnd);
		var candidate = text.Remove(start, length).Insert(start, e.Text ?? string.Empty);
		e.Handled = candidate != CultureInfo.CurrentCulture.NumberFormat.NegativeSign && !int.TryParse(candidate, out _);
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
		txtQuantity.Focus();
		txtQuantity.SelectAll();
	}
}
