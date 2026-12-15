using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsCAM.CadCam.DrawingHelperForms.InputParamClasses;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Property;

public partial class UcPolygonInputControl : UcDrawingPropertyInputControlBase
{
	private bool bool_0;

	public UcPolygonInputControl()
	{
		InitializeComponent();
		DialogHelper.ApplyLocalizedResources(this, "ucpolygoninputcontrol");
	}

	public UcPolygonInputControl(PolygonInputParameter drawingObjectParameter)
		: base(drawingObjectParameter)
	{
		InitializeComponent();
		DialogHelper.ApplyLocalizedResources(this, "ucpolygoninputcontrol");
		ShapeType = CommonEnums.eShape.Polygon;
	}

	private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
	{
		DataContext = this;
		FocusControl(txtSides, DispatcherPriority.Render);
	}
}
