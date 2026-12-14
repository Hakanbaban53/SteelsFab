using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcBevelCuttingSequence : UserControlBase, INotifyPropertyChanged, IComponentConnector
{
	public delegate void OnCuttingSequenceChanged(List<BevelCuttingType> list_0);

	private static readonly DependencyProperty dependencyProperty_0 = DependencyProperty.Register("Configuration", typeof(Configuration), typeof(UcBevelCuttingSequence));

	private static readonly DependencyProperty dependencyProperty_1 = DependencyProperty.Register("CuttingSequence", typeof(BevelCuttingSequence), typeof(UcBevelCuttingSequence));

	private OnCuttingSequenceChanged onCuttingSequenceChanged_0;

	private PropertyChangedEventHandler propertyChangedEventHandler_0;

	private bool bool_0;

	[CompilerGenerated]
	private bool bool_1;

	[Browsable(true)]
	public Configuration Configuration
	{
		get
		{
			return (Configuration)GetValue(dependencyProperty_0);
		}
		set
		{
			SetValue(dependencyProperty_0, value);
		}
	}

	public BevelCuttingSequence CuttingSequence
	{
		get
		{
			return (BevelCuttingSequence)GetValue(dependencyProperty_1);
		}
		set
		{
			SetValue(dependencyProperty_1, value);
			OnPropertyChanged("CuttingSequence");
		}
	}

	[Browsable(true)]
	public bool SaveCuttingSequenceOnSelectionChanged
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

	public event PropertyChangedEventHandler PropertyChanged
	{
		add
		{
			PropertyChangedEventHandler propertyChangedEventHandler = propertyChangedEventHandler_0;
			PropertyChangedEventHandler propertyChangedEventHandler2;
			do
			{
				propertyChangedEventHandler2 = propertyChangedEventHandler;
				PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, value);
				propertyChangedEventHandler = Interlocked.CompareExchange(ref propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
			}
			while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
		}
		remove
		{
			PropertyChangedEventHandler propertyChangedEventHandler = propertyChangedEventHandler_0;
			PropertyChangedEventHandler propertyChangedEventHandler2;
			do
			{
				propertyChangedEventHandler2 = propertyChangedEventHandler;
				PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, value);
				propertyChangedEventHandler = Interlocked.CompareExchange(ref propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
			}
			while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
		}
	}

	public event OnCuttingSequenceChanged OnChangeCuttingSequence
	{
		add
		{
			OnCuttingSequenceChanged onCuttingSequenceChanged = onCuttingSequenceChanged_0;
			OnCuttingSequenceChanged onCuttingSequenceChanged2;
			do
			{
				onCuttingSequenceChanged2 = onCuttingSequenceChanged;
				OnCuttingSequenceChanged value2 = (OnCuttingSequenceChanged)Delegate.Combine(onCuttingSequenceChanged2, value);
				onCuttingSequenceChanged = Interlocked.CompareExchange(ref onCuttingSequenceChanged_0, value2, onCuttingSequenceChanged2);
			}
			while ((object)onCuttingSequenceChanged != onCuttingSequenceChanged2);
		}
		remove
		{
			OnCuttingSequenceChanged onCuttingSequenceChanged = onCuttingSequenceChanged_0;
			OnCuttingSequenceChanged onCuttingSequenceChanged2;
			do
			{
				onCuttingSequenceChanged2 = onCuttingSequenceChanged;
				OnCuttingSequenceChanged value2 = (OnCuttingSequenceChanged)Delegate.Remove(onCuttingSequenceChanged2, value);
				onCuttingSequenceChanged = Interlocked.CompareExchange(ref onCuttingSequenceChanged_0, value2, onCuttingSequenceChanged2);
			}
			while ((object)onCuttingSequenceChanged != onCuttingSequenceChanged2);
		}
	}

	protected virtual void OnOnChangeCuttingSequence(List<BevelCuttingType> list_0)
	{
		onCuttingSequenceChanged_0?.Invoke(list_0);
	}

	public UcBevelCuttingSequence()
	{
		InitializeComponent();
		DataContext = this;
	}

	public void UpdateControl()
	{
		SetLanguangeDictionary();
		method_0();
	}

	public void SaveBevelCuttingSequesnce()
	{
		if (Configuration != null)
		{
			List<BevelCuttingType> bevelCuttingSequence = GetBevelCuttingSequence();
			if (bevelCuttingSequence != null)
			{
				Configuration.BevelSetting.BevelCuttingSequence = bevelCuttingSequence;
				Configuration.Save(Configuration);
				Configuration.ReadAndUpdateLastJobConfig();
				OnOnChangeCuttingSequence(bevelCuttingSequence);
			}
		}
	}

	public List<BevelCuttingType> GetBevelCuttingSequence()
	{
		if (cmbBevelSequence1.SelectedValue != null && cmbBevelSequence2.SelectedValue != null && cmbBevelSequence3.SelectedValue != null)
		{
			List<BevelCuttingType> list = new List<BevelCuttingType>();
			list.Add((BevelCuttingType)cmbBevelSequence1.SelectedValue);
			list.Add((BevelCuttingType)cmbBevelSequence2.SelectedValue);
			list.Add((BevelCuttingType)cmbBevelSequence3.SelectedValue);
			return list;
		}
		return null;
	}

	private void method_0()
	{
		if (Configuration == null || TargetApplicationMode != CurrentApplicationMode)
		{
			return;
		}
		List<BevelCuttingType> bevelCuttingSequence = Configuration.BevelSetting.BevelCuttingSequence;
		cmbBevelSequence1.Items.Clear();
		cmbBevelSequence2.Items.Clear();
		cmbBevelSequence3.Items.Clear();
		if (bevelCuttingSequence == null)
		{
			bevelCuttingSequence = BevelSetting.DefaultSetting().BevelCuttingSequence;
		}
		for (int i = 0; i < bevelCuttingSequence.Count; i++)
		{
			KeyValuePair<BevelCuttingType, string> keyValuePair = new KeyValuePair<BevelCuttingType, string>(bevelCuttingSequence[i], method_1(bevelCuttingSequence[i].ToString()));
			cmbBevelSequence1.Items.Add(keyValuePair);
			switch (i)
			{
			case 1:
				cmbBevelSequence2.Items.Add(keyValuePair);
				break;
			case 2:
				cmbBevelSequence2.Items.Add(keyValuePair);
				cmbBevelSequence3.Items.Add(keyValuePair);
				break;
			}
		}
		if (CuttingSequence == null)
		{
			return;
		}
		try
		{
			KeyValuePair<BevelCuttingType, string> keyValuePair2 = new KeyValuePair<BevelCuttingType, string>(CuttingSequence.First.Key, method_1(CuttingSequence.First.Key.ToString()));
			KeyValuePair<BevelCuttingType, string> keyValuePair3 = new KeyValuePair<BevelCuttingType, string>(CuttingSequence.Second.Key, method_1(CuttingSequence.Second.Key.ToString()));
			KeyValuePair<BevelCuttingType, string> keyValuePair4 = new KeyValuePair<BevelCuttingType, string>(CuttingSequence.Third.Key, method_1(CuttingSequence.Third.Key.ToString()));
			cmbBevelSequence1.SelectedItem = keyValuePair2;
			cmbBevelSequence2.SelectedItem = keyValuePair3;
			cmbBevelSequence3.SelectedItem = keyValuePair4;
		}
		catch (Exception)
		{
		}
	}

	private string method_1(string string_0)
	{
		object obj = FindResource(string_0);
		return obj.ToString();
	}

	private void UserControl_Loaded(object sender, RoutedEventArgs e)
	{
		method_0();
	}

	private void cmbBevelSequence1_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (sender is ComboBox comboBox && comboBox.Items.Count > 0 && comboBox.SelectedValue != null)
		{
			cmbBevelSequence2.Items.Clear();
			BevelCuttingType bevelCuttingType = (BevelCuttingType)comboBox.SelectedValue;
			foreach (KeyValuePair<BevelCuttingType, string> item in (IEnumerable)cmbBevelSequence1.Items)
			{
				if (item.Key != bevelCuttingType)
				{
					cmbBevelSequence2.Items.Add(item);
				}
			}
			cmbBevelSequence2.SelectedIndex = 0;
			if (SaveCuttingSequenceOnSelectionChanged && !Configuration.BevelSetting.BevelCuttingSequence[0].Equals(bevelCuttingType))
			{
				SaveBevelCuttingSequesnce();
			}
		}
		e.Handled = true;
	}

	private void cmbBevelSequence2_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (sender is ComboBox comboBox && comboBox.Items.Count > 0 && comboBox.SelectedValue != null)
		{
			cmbBevelSequence3.Items.Clear();
			BevelCuttingType bevelCuttingType = (BevelCuttingType)comboBox.SelectedValue;
			foreach (KeyValuePair<BevelCuttingType, string> item in (IEnumerable)cmbBevelSequence2.Items)
			{
				if (item.Key != bevelCuttingType)
				{
					cmbBevelSequence3.Items.Add(item);
				}
			}
			cmbBevelSequence3.SelectedIndex = 0;
			if (SaveCuttingSequenceOnSelectionChanged && !Configuration.BevelSetting.BevelCuttingSequence[1].Equals(bevelCuttingType))
			{
				SaveBevelCuttingSequesnce();
			}
		}
		e.Handled = true;
	}

	private void cmbBevelSequence3_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (sender is ComboBox comboBox && comboBox.Items.Count > 0 && SaveCuttingSequenceOnSelectionChanged && comboBox.SelectedValue != null && !Configuration.BevelSetting.BevelCuttingSequence[2].Equals(comboBox.SelectedValue))
		{
			SaveBevelCuttingSequesnce();
		}
		e.Handled = true;
	}

	protected void OnPropertyChanged(string string_0)
	{
		if (propertyChangedEventHandler_0 != null)
		{
			propertyChangedEventHandler_0(this, new PropertyChangedEventArgs(string_0));
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate method_2(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}
}
