using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Threading;
using SteelsCAM.CadCam.DrawingHelperForms;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls;

public partial class UcLinePropertyInputControl : UcDrawingPropertyInputControlBase, IComponentConnector
{
	private bool bool_0;

	private UcLinePropertyInputControl()
	{
		InitializeComponent();
	}

	public UcLinePropertyInputControl(IShapeParameter drawingObjectParameter)
		: base(new LineInputParam(drawingObjectParameter.CloneParameter() as LineParameter))
	{
		InitializeComponent();
		SetButtonEvents(ucButtonsControl);
		DataContext = this;
	}

	private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
	{
		FocusControl(txtStartPointX, DispatcherPriority.Render);
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal Delegate method_3(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}
}
