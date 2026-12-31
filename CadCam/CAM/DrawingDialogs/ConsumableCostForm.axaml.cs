using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.Base;
using System.Diagnostics;
using System;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;
using SteelsFab.CadCam.CAM.Reports;
using SteelsFab.Localization;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class ConsumableCostForm : UserControl
    {
        private readonly ConsumableCostInfo consumableCostInfo;
        internal string? Title => (string?)Resources["ConsumableCost"];
        internal event Action? Finished;

        internal sealed class CurrencyOption(string code, string culture, string name)
        {
            public string Code { get; } = code;
            public string Culture { get; } = culture;
            public string Name { get; } = name;
            public string Flag { get; } = "CurrencyFlags/" + string.Concat(code.Select(char.ToLowerInvariant));
            public string Symbol { get; } = new RegionInfo(culture).CurrencySymbol;
        }

        public ConsumableCostForm()
        {
            InitializeComponent();
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            DialogHelper.ApplyLocalizedResources(this, "frmconsumablecostmanagment");
            consumableCostInfo = ConsumableCostHelper.GetConsumableCostInfo();
            validationMessage.Text = LocalizedText.Get("Messages.INVALID_PROPERTY_VALUE_MESSAGE");
            AddHandler(TextBox.TextChangedEvent, (_, _) => validationMessage.IsVisible = false);
            CurrencyOption[] currencies =
            [
                CreateCurrency("USD", "en-US"),
                CreateCurrency("TRY", "tr-TR"),
                CreateCurrency("EUR", "de-DE"),
                CreateCurrency("GBP", "en-GB"),
                CreateCurrency("RUB", "ru-RU"),
                CreateCurrency("PLN", "pl-PL"),
                CreateCurrency("HUF", "hu-HU"),
                CreateCurrency("BRL", "pt-BR"),
            ];
            cbCurrency.ItemsSource = currencies;
            RestoreSavedValues();
        }

        private void OnSaveClick(object sender, RoutedEventArgs e)
        {
            foreach (PropertyInputBox input in this.GetVisualDescendants().OfType<PropertyInputBox>())
            {
                if (string.IsNullOrEmpty(input.Text))
                {
                    input.SetCurrentValue(TextBox.TextProperty, "0");
                }

                if (!input.TryCommit())
                {
                    validationMessage.IsVisible = Classes.Contains("touch");
                    DialogHelper.ReportInvalidNumber(input);
                    return;
                }
            }
            ConsumableCostInfo edited = (ConsumableCostInfo?)DataContext ?? throw new UnreachableException("DataContext has no value.");
            if (cbCurrency.SelectedItem is CurrencyOption selected)
            {
                edited.Currency = selected.Culture;
            }

            _ = ConsumableCostHelper.SaveConsumableCostInfo(edited);
            Finished?.Invoke();
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            Finished?.Invoke();
        }

        private void OnResetClick(object sender, RoutedEventArgs e)
        {
            RestoreSavedValues();
        }

        internal void FocusCurrency()
        {
            _ = cbCurrency.Focus();
        }

        private void RestoreSavedValues()
        {
            validationMessage.IsVisible = false;
            DataContext = consumableCostInfo.Clone();
            cbCurrency.SelectedItem = cbCurrency.Items.OfType<CurrencyOption>()
                .FirstOrDefault(option => option.Culture == consumableCostInfo.Currency) ?? cbCurrency.Items[0];
        }

        private CurrencyOption CreateCurrency(string code, string culture)
        {
            return new(code, culture, DialogHelper.FindLocalizedResource(this, code) ?? code);
        }
    }
}
