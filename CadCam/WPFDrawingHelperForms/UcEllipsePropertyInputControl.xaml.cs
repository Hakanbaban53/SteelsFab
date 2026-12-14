using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Threading;
using SteelsCAM.CadCam.DrawingHelperForms;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcEllipsePropertyInputControl : UcDrawingPropertyInputControlBase, IComponentConnector
{
	private bool bool_0;

	private UcEllipsePropertyInputControl()
	{
		InitializeComponent();
	}

	public UcEllipsePropertyInputControl(IShapeParameter drawingObjectParameter)
		: base(new EllipseInputParam(drawingObjectParameter.CloneParameter() as EllipseParameter))
	{
		InitializeComponent();
		SetButtonEvents(ucButtonsControl);
	}

	private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
	{
		DataContext = this;
		FocusControl(txtCenterPointX, DispatcherPriority.Render);
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal Delegate method_3(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}
}
