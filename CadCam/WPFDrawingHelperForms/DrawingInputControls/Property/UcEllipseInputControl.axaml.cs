using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsCAM.CadCam.DrawingHelperForms.InputParamClasses;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Property;

public partial class UcEllipseInputControl : UcDrawingPropertyInputControlBase
{
	private bool bool_0;

	public UcEllipseInputControl() : this(new EllipseInputParameter(new EllipseParameter(new UnitPoint(0, 0), 2, 1, 0)))
	{
	}

	public UcEllipseInputControl(EllipseInputParameter drawingObjectParameter)
		: base(drawingObjectParameter)
	{
		InitializeComponent();
		DialogHelper.ApplyLocalizedResources(this, "ucellipseinputcontrol");
		DataContext = this;
		ShapeType = CommonEnums.eShape.Ellipse;
	}

	private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
	{
		DataContext = this;
		FocusControl(txtCenterPointX, DispatcherPriority.Render);
	}
}
