using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.Base;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.TextInput;
using Avalonia.Interactivity;
using Avalonia.Media;
using SteelsFab.Data.Providers;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class StockSheetEditor : UserControl
    {
        public StockSheetInfo StockSheetInfo { get; }
        public bool CanEditSheetProperties => StockSheetInfo is not StockUsedSheetInfo;
        public bool Accepted { get; private set; }
        internal string Title { get; }
        internal event Action? Finished;

        public StockSheetEditor() : this(new StockSheetInfo(), true)
        {
        }

        internal StockSheetEditor(StockSheetInfo stockSheetInfo2, bool creating)
        {
            StockSheetInfo = stockSheetInfo2;
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "frmstocksheetcreatemodify");
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            Title = DialogHelper.FindLocalizedResource(this, creating ? "CreateStockSheet" : "EditStockSheet") ?? string.Empty;
            LoadFields();
            if (stockSheetInfo2.MeasurementUnit == CommonEnums.EMeasurementUnit.INCH)
            {
                lblUnitPrice.Content = Resources["UnitPriceLbs"];
            }
            DataContext = StockSheetInfo;
        }

        internal void UseTouchLayout()
        {
            Classes.Add("touch");
            foreach (PropertyInputBox input in new[] { txtWidth, txtHeight, txtQuantity, txtCost })
            {
                TextInputOptions.SetContentType(input, TextInputContentType.Number);
                input.FlowDirection = FlowDirection.LeftToRight;
            }
        }

        private void LoadFields()
        {
            int materialId = StockSheetInfo.MaterialId;
            int thicknessId = StockSheetInfo.MaterialThicknessId;
            cmbMachine.ItemsSource = MachineMasterDataProvider.GetMachineMastersMachineNames();
            cmbMachine.SelectedValue = StockSheetInfo.MachineId;
            cmbMaterial.SelectedValue = materialId;
            cmbThickness.SelectedValue = thicknessId;
            if (cmbThickness.SelectedItem == null)
            {
                int key = cmbThickness.Items.Cast<KeyValuePair<int, double>>()
                    .FirstOrDefault(thickness => thickness.Value == StockSheetInfo.MaterialThickness).Key;
                if (key > 0)
                {
                    StockSheetInfo.MaterialThicknessId = key;
                }
            }
        }

        private void OnOKClick(object sender, RoutedEventArgs e)
        {
            foreach (PropertyInputBox input in new[] { txtWidth, txtHeight, txtQuantity, txtCost })
            {
                if (!input.IsEnabled)
                {
                    continue;
                }

                if (string.IsNullOrEmpty(input.Text))
                {
                    input.SetCurrentValue(TextBox.TextProperty, "0");
                }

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
            foreach ((Control field, string property) in new (Control, string)[]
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
                ToolTip.SetTip(field, string.IsNullOrEmpty(error) ? null : error);
                if (string.IsNullOrEmpty(error))
                {
                    continue;
                }

                _ = field.Focus();
                ToolTip.SetIsOpen(field, true);
                return;
            }
            if (CanEditSheetProperties)
            {
                if (cmbMachine.SelectedItem is KeyValuePair<int, string> machine)
                {
                    StockSheetInfo.MachineName = machine.Value;
                }

                if (cmbMaterial.SelectedItem is KeyValuePair<int, string> material)
                {
                    StockSheetInfo.MaterialName = material.Value;
                }

                if (cmbThickness.SelectedItem is KeyValuePair<int, double> thickness)
                {
                    StockSheetInfo.MaterialThickness = thickness.Value;
                }
            }
            Accepted = true;
            Finished?.Invoke();
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            Finished?.Invoke();
        }

        private void OnMachineSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            cmbMaterial.ItemsSource = cmbMachine.SelectedItem is KeyValuePair<int, string> machine
                ? MaterialMasterDataProvider.Instance.GetMaterialMasterByMachineId(machine.Key)
                : null;
        }

        private void OnMaterialSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            cmbThickness.ItemsSource = cmbMaterial.SelectedItem is KeyValuePair<int, string> material
                ? MaterialThicknessDataProvider.Instance.GetMaterialThicknessValues(material.Key)
                : null;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (cmbMachine.SelectedIndex < 0 && cmbMachine.Items.Count > 0)
            {
                cmbMachine.SelectedIndex = 0;
            }
            if (!Classes.Contains("touch"))
            {
                _ = txtCode.Focus();
            }
        }

        private void OnTextboxGotFocus(object sender, FocusChangedEventArgs e)
        {
            ((TextBox)sender).SelectAll();
        }
    }
}
