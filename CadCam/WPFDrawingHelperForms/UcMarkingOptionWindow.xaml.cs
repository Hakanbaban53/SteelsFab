using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcMarkingOptionWindow : WindowBase, IComponentConnector
{
	private const string string_0 = "[^0-9.]";

	public static readonly DependencyProperty EnglishViewVisibilityProperty = DependencyProperty.Register("EnglishViewVisibility", typeof(bool), typeof(UcMarkingOptionWindow), new PropertyMetadata(false));

	public static readonly DependencyProperty TurkishViewVisibilityProperty = DependencyProperty.Register("TurkishViewVisibility", typeof(bool), typeof(UcMarkingOptionWindow), new PropertyMetadata(false));

	private bool bool_0;

	[CompilerGenerated]
	private MarkingOptions markingOptions_0;

	[CompilerGenerated]
	private MarkingOptionValueModel markingOptionValueModel_0;

	[CompilerGenerated]
	private double double_0;

	[CompilerGenerated]
	private bool bool_1;

	[CompilerGenerated]
	private string string_1;

	[CompilerGenerated]
	private OperationType operationType_0;

	public MarkingOptions SelectedMarkingOption
	{
		[CompilerGenerated]
		get
		{
			return markingOptions_0;
		}
		[CompilerGenerated]
		set
		{
			markingOptions_0 = value;
		}
	}

	public MarkingOptionValueModel MarkingOptionsValue
	{
		[CompilerGenerated]
		get
		{
			return markingOptionValueModel_0;
		}
		[CompilerGenerated]
		set
		{
			markingOptionValueModel_0 = value;
		}
	}

	public double SelectedMarkingValue
	{
		[CompilerGenerated]
		get
		{
			return double_0;
		}
		[CompilerGenerated]
		set
		{
			double_0 = value;
		}
	}

	public bool IsOverWrite
	{
		[CompilerGenerated]
		get
		{
			return bool_1;
		}
		[CompilerGenerated]
		set
		{
			bool_1 = value;
		}
	}

	public string CurrentUnitType
	{
		[CompilerGenerated]
		get
		{
			return string_1;
		}
		[CompilerGenerated]
		set
		{
			string_1 = value;
		}
	}

	public OperationType CurrentOperationType
	{
		[CompilerGenerated]
		get
		{
			return operationType_0;
		}
		[CompilerGenerated]
		set
		{
			operationType_0 = value;
		}
	}

	public bool EnglishViewVisibility
	{
		get
		{
			return (bool)GetValue(EnglishViewVisibilityProperty);
		}
		set
		{
			SetValue(EnglishViewVisibilityProperty, value);
		}
	}

	public bool TurkishViewVisibility
	{
		get
		{
			return (bool)GetValue(TurkishViewVisibilityProperty);
		}
		set
		{
			SetValue(TurkishViewVisibilityProperty, value);
		}
	}

	public UcMarkingOptionWindow(CommonEnums.eApplicationMode eApplicationMode_0)
	{
		Configuration configuration = Configuration.GetConfiguration();
		if (configuration.CurrentLanguage == CommonEnums.eLanguare.Turkey)
		{
			TurkishViewVisibility = true;
			EnglishViewVisibility = false;
		}
		else
		{
			TurkishViewVisibility = false;
			EnglishViewVisibility = true;
		}
		InitializeComponent();
		CurrentUnitType = configuration.MeasurementUnit.ToString();
		MarkingOptionsValue = new MarkingOptionValueModel(configuration.MarkigOptionValueSetting);
		DataObject.AddPastingHandler(TbMarkDrillingEn, method_1);
		DataContext = this;
	}

	private void method_1(object sender, DataObjectPastingEventArgs e)
	{
		if (e.SourceDataObject.GetDataPresent(DataFormats.UnicodeText, autoConvert: true))
		{
			e.SourceDataObject.GetData(DataFormats.UnicodeText);
		}
	}

	private void UcMarkingOptionWindow_OnLoaded(object sender, RoutedEventArgs e)
	{
		RbtMarkDrilling.IsChecked = EnglishViewVisibility;
		RbtMarkDrillingTurkish.IsChecked = TurkishViewVisibility;
	}

	private void ApplyTurkish_Click(object sender, RoutedEventArgs e)
	{
		if (!method_2())
		{
			return;
		}
		Window window = method_5();
		if (window != null)
		{
			try
			{
				Configuration configuration = Configuration.GetConfiguration();
				method_3();
				configuration.MarkigOptionValueSetting = MarkingOptionsValue.GetConfigurableValue();
				Configuration.Save(configuration);
				Configuration.ReadAndUpdateLastJobConfig();
				window.DialogResult = true;
				CurrentOperationType = OperationType.Apply;
			}
			catch (Exception exception_)
			{
				ExceptionHelper.LogError(exception_);
			}
			window.Close();
		}
	}

	private void RevertTr_Click(object sender, RoutedEventArgs e)
	{
		if (!method_2())
		{
			return;
		}
		Window window = method_5();
		if (window != null)
		{
			try
			{
				Configuration configuration = Configuration.GetConfiguration();
				method_3();
				configuration.MarkigOptionValueSetting = MarkingOptionsValue.GetConfigurableValue();
				Configuration.Save(configuration);
				Configuration.ReadAndUpdateLastJobConfig();
				window.DialogResult = true;
				CurrentOperationType = OperationType.Revert;
			}
			catch (InvalidOperationException)
			{
			}
			window.Close();
		}
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e)
	{
		Window window = method_5();
		if (window != null)
		{
			try
			{
				window.DialogResult = false;
			}
			catch (InvalidOperationException)
			{
			}
			window.Close();
		}
	}

	private bool method_2()
	{
		if (Validation.GetHasError(this))
		{
			return false;
		}
		List<Control> list = WPFCommon.GetTypedChild<Control>(this).Where(Validation.GetHasError).ToList();
		if (list.Any())
		{
			foreach (Control item in list)
			{
				RadioButton radioButton = WPFCommon.FindVisualChildren<RadioButton>(item.Parent).FirstOrDefault();
				if (radioButton != null && radioButton.IsChecked == true)
				{
					radioButton.Focus();
					return false;
				}
			}
		}
		return true;
	}

	private void method_3()
	{
		switch (SelectedMarkingOption)
		{
		case MarkingOptions.MarkDrillingPoint:
		{
			string validValue4 = MarkingOptionsValue.GetValidValue(MarkingOptionsValue.MarkDrillingPoint);
			if (method_4(validValue4))
			{
				SelectedMarkingValue = Convert.ToDouble(validValue4);
			}
			break;
		}
		case MarkingOptions.PierceDrillingPoint:
		{
			string validValue2 = MarkingOptionsValue.GetValidValue(MarkingOptionsValue.PierceDrillingPoint);
			if (method_4(validValue2))
			{
				SelectedMarkingValue = Convert.ToDouble(validValue2);
			}
			break;
		}
		case MarkingOptions.MarkCirclePoint:
		{
			string validValue3 = MarkingOptionsValue.GetValidValue(MarkingOptionsValue.MarkCirclePoint);
			if (method_4(validValue3))
			{
				SelectedMarkingValue = Convert.ToDouble(validValue3);
			}
			break;
		}
		case MarkingOptions.MarkCenterCross:
		{
			string validValue = MarkingOptionsValue.GetValidValue(MarkingOptionsValue.MarkCenterCross);
			if (method_4(validValue))
			{
				SelectedMarkingValue = Convert.ToDouble(validValue);
			}
			break;
		}
		}
	}

	private bool method_4(string string_2)
	{
		if (double.TryParse(string_2, out var result) && !double.IsNaN(result))
		{
			return !double.IsInfinity(result);
		}
		return false;
	}

	private Window method_5()
	{
		return Window.GetWindow(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate method_6(Type type_0, string string_2)
	{
		return Delegate.CreateDelegate(type_0, this, string_2);
	}
}
