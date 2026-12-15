using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsCAM.CadCam.WPFCustomControlsLib.NumericTextBox;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcMarkingOptionWindow : Window
{
	public bool Accepted { get; private set; }
	public MarkingOptions SelectedMarkingOption { get; private set; }
	public MarkingOptionValueModel MarkingOptionsValue { get; }
	public double SelectedMarkingValue { get; private set; }
	public bool IsOverWrite { get; set; }
	public string CurrentUnitType { get; }
	public OperationType CurrentOperationType { get; private set; }
	public bool EnglishViewVisibility => !TurkishViewVisibility;
	public bool TurkishViewVisibility { get; }

	public UcMarkingOptionWindow()
	{
		var configuration = Configuration.GetConfiguration();
		TurkishViewVisibility = configuration.CurrentLanguage == CommonEnums.eLanguare.Turkey;
		CurrentUnitType = configuration.MeasurementUnit.ToString();
		MarkingOptionsValue = new MarkingOptionValueModel(configuration.MarkigOptionValueSetting);
		InitializeComponent();
		DataContext = this;
		DialogHelper.ApplyDialogResources(this, "ucmarkingoptionwindow");
	}

	private void UcMarkingOptionWindow_OnLoaded(object sender, RoutedEventArgs e)
	{
		if (TurkishViewVisibility)
			RbtMarkDrillingTurkish.IsChecked = true;
		else
			RbtMarkDrilling.IsChecked = true;
	}

	private void MarkingOption_Checked(object sender, RoutedEventArgs e)
	{
		if (sender is RadioButton { IsChecked: true, Tag: MarkingOptions option })
			SelectedMarkingOption = option;
	}

	private void ApplyTurkish_Click(object sender, RoutedEventArgs e) => Complete(OperationType.Apply);

	private void RevertTr_Click(object sender, RoutedEventArgs e) => Complete(OperationType.Revert);

	private void btnCancel_Click(object sender, RoutedEventArgs e) => Close();

	private void Complete(OperationType operation)
	{
		if (!TryReadValues())
			return;

		try
		{
			var settings = MarkingOptionsValue.GetConfigurableValue();
			SelectedMarkingValue = SelectedMarkingOption switch
			{
				MarkingOptions.MarkDrillingPoint => settings.MarkDrillingPoint,
				MarkingOptions.PierceDrillingPoint => settings.PierceDrillingPoint,
				MarkingOptions.MarkCirclePoint => settings.MarkCirclePoint,
				MarkingOptions.MarkCenterCross => settings.MarkCenterCross,
				_ => throw new ArgumentOutOfRangeException(nameof(SelectedMarkingOption))
			};
			var configuration = Configuration.GetConfiguration();
			configuration.MarkigOptionValueSetting = settings;
			Configuration.Save(configuration);
			Configuration.ReadAndUpdateLastJobConfig();
			CurrentOperationType = operation;
			Accepted = true;
		}
		catch (Exception exception)
		{
			ExceptionHelper.LogError(exception);
		}
		Close();
	}

	private bool TryReadValues()
	{
		MarkingCustomTextBox[] inputs = TurkishViewVisibility
			? [TbMarkDrillingTr, TbPierceDrillingTr, TbMarkCircleTr, TbMarkCenterCrossTr]
			: [TbMarkDrillingEn, TbPierceDrillingBoxEn, TbMarkCircleEn, TbMarkCenterCrossEn];
		foreach (var input in inputs)
		{
			if (!MarkingCustomTextBox.IsValidValue(input.Text, input.UnitType))
			{
				DialogHelper.ReportInvalidNumber(input);
				return false;
			}
		}

		MarkingOptionsValue.MarkDrillingPoint = inputs[0].Text;
		MarkingOptionsValue.PierceDrillingPoint = inputs[1].Text;
		MarkingOptionsValue.MarkCirclePoint = inputs[2].Text;
		MarkingOptionsValue.MarkCenterCross = inputs[3].Text;
		return true;
	}
}
