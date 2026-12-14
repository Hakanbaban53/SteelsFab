using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Command;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class FrmEditPartQuantityDialog : Window
{
	public bool IsCancel { get; set; } = true;

	public IPartInfo PartInfo { get; set; }

	public FrmEditPartQuantityDialog()
	{
		InitializeComponent();
		DialogHelper.ApplyDialogResources(this, "frmeditpartquantitydialog");
		txtQuantity.AddHandler(TextInputEvent, Quantity_TextInput, RoutingStrategies.Tunnel);
	}

	public FrmEditPartQuantityDialog(IPartInfo partInfo) : this()
	{
		PartInfo = partInfo;
		DataContext = partInfo;
		txtQuantity.Text = partInfo.TotalParts.ToString(CultureInfo.CurrentCulture);
		rbtnInclude.IsChecked = !partInfo.Exclude;
		rbtnExclude.IsChecked = partInfo.Exclude;
		btnOk.IsEnabled = true;
	}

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
		Close();
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e) => Close();

	private void Window_Opened(object sender, EventArgs e) => txtQuantity.Focus();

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

	private void ShowQuantityError(string key)
	{
		QuantityError.Text = CommonFunction.GetUIMessage(key);
		QuantityError.IsVisible = true;
		txtQuantity.Classes.Set("invalid", true);
		txtQuantity.Focus();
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
}
