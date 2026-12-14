using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class EssiGenerationTypeDialog : WindowBase, IComponentConnector
{
	private bool bool_0;

	[CompilerGenerated]
	private int int_0;

	public int SelectedType
	{
		[CompilerGenerated]
		get
		{
			return int_0;
		}
		[CompilerGenerated]
		set
		{
			int_0 = value;
		}
	}

	public EssiGenerationTypeDialog()
	{
		InitializeComponent();
	}

	private void btnOk_Click(object sender, RoutedEventArgs e)
	{
		if (essiType1.IsChecked ?? false)
		{
			SelectedType = 1;
		}
		else if (essiType2.IsChecked ?? false)
		{
			SelectedType = 2;
		}
		else
		{
			SelectedType = 1;
		}
		Close();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate method_1(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}
}
