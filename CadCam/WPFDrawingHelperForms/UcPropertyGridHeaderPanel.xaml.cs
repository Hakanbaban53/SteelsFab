using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows.Controls;
using System.Windows.Markup;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcPropertyGridHeaderPanel : UserControl, IComponentConnector
{
	private bool bool_0;

	public UcPropertyGridHeaderPanel()
	{
		InitializeComponent();
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal Delegate method_0(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}
}
