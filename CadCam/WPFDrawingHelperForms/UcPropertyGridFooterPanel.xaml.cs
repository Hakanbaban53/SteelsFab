using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcPropertyGridFooterPanel : UserControl, IComponentConnector
{
	private static readonly DependencyProperty dependencyProperty_0 = DependencyProperty.Register("PropertyName", typeof(string), typeof(UcPropertyGridFooterPanel));

	private static readonly DependencyProperty dependencyProperty_1 = DependencyProperty.Register("PropertyDescription", typeof(string), typeof(UcPropertyGridFooterPanel));

	private bool bool_0;

	[Browsable(true)]
	public string PropertyName
	{
		get
		{
			return (string)GetValue(dependencyProperty_0);
		}
		set
		{
			SetValue(dependencyProperty_0, value);
		}
	}

	[Browsable(true)]
	public string PropertyDescription
	{
		get
		{
			return (string)GetValue(dependencyProperty_1);
		}
		set
		{
			SetValue(dependencyProperty_1, value);
		}
	}

	public UcPropertyGridFooterPanel()
	{
		InitializeComponent();
	}

	private void UserControl_Loaded(object sender, RoutedEventArgs e)
	{
		DataContext = this;
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal Delegate method_0(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}
}
