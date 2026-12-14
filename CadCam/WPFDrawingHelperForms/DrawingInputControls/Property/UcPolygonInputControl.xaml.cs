using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Threading;
using SteelsCAM.CadCam.DrawingHelperForms.InputParamClasses;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Property;

public partial class UcPolygonInputControl : UcDrawingPropertyInputControlBase, IComponentConnector
{
	private bool bool_0;

	public UcPolygonInputControl()
	{
		InitializeComponent();
	}

	public UcPolygonInputControl(PolygonInputParameter drawingObjectParameter)
		: base(drawingObjectParameter)
	{
		InitializeComponent();
		ShapeType = CommonEnums.eShape.Polygon;
	}

	private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
	{
		DataContext = this;
		FocusControl(txtSides, DispatcherPriority.Render);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate method_3(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}
}
