using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;
using SteelsCAM.Data.Providers;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class FrmStockSheetCreateModify : Window
{
	public StockSheetInfo StockSheetInfo { get; }
	public bool CanEditSheetProperties => StockSheetInfo is not StockUsedSheetInfo;
	public bool Accepted { get; private set; }

	public FrmStockSheetCreateModify() : this(new StockSheetInfo(), true)
	{
	}

	public FrmStockSheetCreateModify(StockSheetInfo stockSheetInfo_1, bool bool_1)
	{
		StockSheetInfo = stockSheetInfo_1;
		InitializeComponent();
		DialogHelper.ApplyDialogResources(this, "frmstocksheetcreatemodify");
		Title = (string)Resources[bool_1 ? "CreateStockSheet" : "EditStockSheet"];
		method_1();
		if (stockSheetInfo_1.MeasurementUnit == CommonEnums.eMeasurementUnit.INCH)
		{
			lblUnitPrice.Content = Resources["UnitPriceLbs"];
		}
		DataContext = StockSheetInfo;
	}

	private void method_1()
	{
		int materialId = StockSheetInfo.MaterialId;
		int thicknessId = StockSheetInfo.MaterialThicknessId;
		cmbMachine.ItemsSource = MachineMasterDataProvider.GetMachineMasterDataProvider().GetMachineMastersMachineNames();
		cmbMachine.SelectedValue = StockSheetInfo.MachineId;
		cmbMaterial.SelectedValue = materialId;
		cmbThickness.SelectedValue = thicknessId;
		if (cmbThickness.SelectedItem == null)
		{
			int key = cmbThickness.Items.Cast<KeyValuePair<int, double>>()
				.FirstOrDefault(thickness => thickness.Value == StockSheetInfo.MaterialThickness).Key;
			if (key > 0)
				StockSheetInfo.MaterialThicknessId = key;
		}
	}

	private void btnOK_Click(object sender, RoutedEventArgs e)
	{
		foreach (var input in new[] { txtWidth, txtHeight, txtQuantity, txtCost })
		{
			if (!input.IsEnabled)
				continue;
			if (string.IsNullOrEmpty(input.Text))
				input.SetCurrentValue(TextBox.TextProperty, "0");
			if (!input.TryCommit())
			{
				DialogHelper.ReportInvalidNumber(input);
				return;
			}
		}
		if (CanEditSheetProperties)
		{
			StockSheetInfo.MachineId = cmbMachine.SelectedValue is int machineId ? machineId : -1;
			StockSheetInfo.MaterialId = cmbMaterial.SelectedValue is int materialId ? materialId : -1;
			StockSheetInfo.MaterialThicknessId = cmbThickness.SelectedValue is int thicknessId ? thicknessId : -1;
		}
		foreach (var (field, property) in new (Control, string)[]
		{
			(txtCode, nameof(StockSheetInfo.Code)),
			(cmbMachine, nameof(StockSheetInfo.MachineId)),
			(cmbMaterial, nameof(StockSheetInfo.MaterialId)),
			(cmbThickness, nameof(StockSheetInfo.MaterialThicknessId)),
			(txtWidth, nameof(StockSheetInfo.Width)),
			(txtHeight, nameof(StockSheetInfo.Height)),
			(txtCost, nameof(StockSheetInfo.Cost)),
		})
		{
			string error = StockSheetInfo[property];
			ToolTip.SetTip(field, error);
			if (string.IsNullOrEmpty(error))
				continue;
			field.Focus();
			ToolTip.SetIsOpen(field, true);
			return;
		}
		if (CanEditSheetProperties)
		{
			if (cmbMachine.SelectedItem is KeyValuePair<int, string> machine)
				StockSheetInfo.MachineName = machine.Value;
			if (cmbMaterial.SelectedItem is KeyValuePair<int, string> material)
				StockSheetInfo.MaterialName = material.Value;
			if (cmbThickness.SelectedItem is KeyValuePair<int, double> thickness)
				StockSheetInfo.MaterialThickness = thickness.Value;
		}
		Accepted = true;
		Close();
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e) => Close();

	private void cmbMachine_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		cmbMaterial.ItemsSource = cmbMachine.SelectedItem is KeyValuePair<int, string> machine
			? MaterialMasterDataProvider.GetMaterialMasterDataProvider().GetMaterialMasterByMachineId(machine.Key)
			: null;
	}

	private void cmbMaterial_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		cmbThickness.ItemsSource = cmbMaterial.SelectedItem is KeyValuePair<int, string> material
			? MaterialThicknessDataProvider.GetMaterialThicknessDataProvider().GetMaterialThicknessValues(material.Key)
			: null;
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		if (cmbMachine.SelectedIndex < 0 && cmbMachine.Items.Count > 0)
		{
			cmbMachine.SelectedIndex = 0;
		}
		txtCode.Focus();
	}

	private void textbox_GotFocus(object sender, FocusChangedEventArgs e) => ((TextBox)sender).SelectAll();
}
