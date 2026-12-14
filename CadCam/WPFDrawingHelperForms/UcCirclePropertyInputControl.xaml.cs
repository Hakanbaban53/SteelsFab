using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Threading;
using SteelsCAM.CadCam.DrawingHelperForms;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcCirclePropertyInputControl : UcDrawingPropertyInputControlBase, IComponentConnector
{
	private bool bool_0;

	private UcCirclePropertyInputControl()
	{
		InitializeComponent();
	}

	public UcCirclePropertyInputControl(IShapeParameter drawingObjectParameter)
		: base(new CircleInputParam(drawingObjectParameter.CloneParameter() as CircleParameter))
	{
		InitializeComponent();
		SetButtonEvents(ucButtonsControl);
	}

	private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
	{
		DataContext = this;
		FocusControl(txtCenterPointX, DispatcherPriority.Render);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate method_3(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}
}
