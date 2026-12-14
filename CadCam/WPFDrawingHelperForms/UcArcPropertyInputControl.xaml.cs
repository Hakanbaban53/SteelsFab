using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Threading;
using SteelsCAM.CadCam.DrawingHelperForms;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcArcPropertyInputControl : UcDrawingPropertyInputControlBase, IComponentConnector
{
	private bool bool_0;

	private UcArcPropertyInputControl()
	{
		InitializeComponent();
	}

	public UcArcPropertyInputControl(IShapeParameter drawingObjectParameter)
		: base((drawingObjectParameter is Arc3Parameter) ? new ArcInputParam((drawingObjectParameter as Arc3Parameter).GetArcParameter()) : new ArcInputParam(drawingObjectParameter.CloneParameter() as ArcParameter))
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
