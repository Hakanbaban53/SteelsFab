using System;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class FrmConsumableCostManagment : Window
{
	private readonly ConsumableCostInfo consumableCostInfo;

	private sealed class CurrencyOption(string code, string culture, string name)
	{
		public string Code { get; } = code;
		public string Culture { get; } = culture;
		public string Name { get; } = name;
		public string Flag { get; } = "CurrencyFlags/" + code.ToLowerInvariant();
		public string Symbol { get; } = new RegionInfo(culture).CurrencySymbol;
	}

	public FrmConsumableCostManagment()
	{
		InitializeComponent();
		DialogHelper.ApplyDialogResources(this, "frmconsumablecostmanagment");
		consumableCostInfo = ConsumableCostHelper.GetConsumableCostInfo();
		DataContext = consumableCostInfo.Clone();
	}

	private void WindowBase_Loaded(object sender, RoutedEventArgs e)
	{
		var currencies = new[]
		{
			CreateCurrency("USD", "en-US"),
			CreateCurrency("TRY", "tr-TR"),
			CreateCurrency("EUR", "de-DE"),
			CreateCurrency("GBP", "en-GB"),
			CreateCurrency("RUB", "ru-RU"),
			CreateCurrency("PLN", "pl-PL"),
			CreateCurrency("HUF", "hu-HU"),
			CreateCurrency("BRL", "pt-BR"),
		};
		cbCurrency.ItemsSource = currencies;
		cbCurrency.SelectedIndex = Math.Max(0,
			Array.FindIndex(currencies, option => option.Culture == consumableCostInfo.Currency));
	}

	private void btnSave_Click(object sender, RoutedEventArgs e)
	{
		foreach (var input in this.GetVisualDescendants().OfType<PropertyInputBox>())
		{
			if (string.IsNullOrEmpty(input.Text))
				input.SetCurrentValue(TextBox.TextProperty, "0");
			if (!input.TryCommit())
			{
				DialogHelper.ReportInvalidNumber(input);
				return;
			}
		}
		var edited = (ConsumableCostInfo)DataContext;
		if (cbCurrency.SelectedItem is CurrencyOption selected)
			edited.Currency = selected.Culture;
		ConsumableCostHelper.SaveConsumableCostInfo(edited);
		Close();
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e) => Close();

	private void btnReset_Click(object sender, RoutedEventArgs e)
	{
		DataContext = consumableCostInfo.Clone();
	}

	private CurrencyOption CreateCurrency(string code, string culture) =>
		new CurrencyOption(code, culture, (string)Resources[code]);
}
