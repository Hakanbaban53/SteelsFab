using SteelsFab.CadCam.Shared.Controls.NumericTextBox;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.Data;
using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class UcMarkingOptionWindow : Window
    {
        public bool Accepted { get; private set; }
        public MarkingOptions SelectedMarkingOption { get; private set; }
        public MarkingOptionValueModel MarkingOptionsValue { get; }
        public double SelectedMarkingValue { get; private set; }
        public bool IsOverWrite { get; set; }
        public string CurrentUnitType { get; }
        public OperationType CurrentOperationType { get; private set; }
        public bool IsTurkishLayout { get; }

        public UcMarkingOptionWindow()
        {
            Configuration configuration = Configuration.GetConfiguration();
            IsTurkishLayout = configuration.CurrentLanguage == CommonEnums.ELanguare.Turkey;
            CurrentUnitType = configuration.MeasurementUnit.ToString();
            MarkingOptionsValue = new MarkingOptionValueModel(configuration.MarkingOptionValueSetting);
            InitializeComponent();
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            DataContext = this;
            DialogHelper.ApplyDialogResources(this, "ucmarkingoptionwindow");
        }

        private void UcMarkingOptionWindow_OnLoaded(object sender, RoutedEventArgs e)
        {
            RbtMarkDrilling.IsChecked = true;
        }

        private void MarkingOption_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton { IsChecked: true, Tag: MarkingOptions option })
            {
                SelectedMarkingOption = option;
            }
        }

        private void Apply_Click(object sender, RoutedEventArgs e)
        {
            Complete(OperationType.Apply);
        }

        private void Revert_Click(object sender, RoutedEventArgs e)
        {
            Complete(OperationType.Revert);
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Complete(OperationType operation)
        {
            if (!TryReadValues())
            {
                return;
            }

            try
            {
                MarkingOptionSettingValue settings = MarkingOptionsValue.GetConfigurableValue();
                SelectedMarkingValue = SelectedMarkingOption switch
                {
                    MarkingOptions.MarkDrillingPoint => settings.MarkDrillingPoint,
                    MarkingOptions.PierceDrillingPoint => settings.PierceDrillingPoint,
                    MarkingOptions.MarkCirclePoint => settings.MarkCirclePoint,
                    MarkingOptions.MarkCenterCross => settings.MarkCenterCross,
                    _ => throw new InvalidOperationException($"Unsupported marking option: {SelectedMarkingOption}.")
                };
                Configuration configuration = Configuration.GetConfiguration();
                configuration.MarkingOptionValueSetting = settings;
                Configuration.Save(configuration);
                Configuration.ReadAndUpdateLastJobConfig();
                CurrentOperationType = operation;
                Accepted = true;
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
            Close();
        }

        private bool TryReadValues()
        {
            foreach (MarkingCustomTextBox input in new[] { TbMarkDrilling, TbPierceDrilling, TbMarkCircle, TbMarkCenterCross })
            {
                if (!MarkingCustomTextBox.IsValidValue(input.Text, input.UnitType))
                {
                    DialogHelper.ReportInvalidNumber(input);
                    return false;
                }
            }

            MarkingOptionsValue.MarkDrillingPoint = TbMarkDrilling.Text ?? string.Empty;
            MarkingOptionsValue.PierceDrillingPoint = TbPierceDrilling.Text ?? string.Empty;
            MarkingOptionsValue.MarkCirclePoint = TbMarkCircle.Text ?? string.Empty;
            MarkingOptionsValue.MarkCenterCross = TbMarkCenterCross.Text ?? string.Empty;
            return true;
        }
    }
}
