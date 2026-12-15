using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsCAM.CadCam.DrawingHelperForms;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcEllipsePropertyInputControl : UcDrawingPropertyInputControlBase
{
	private bool bool_0;

	public UcEllipsePropertyInputControl() : this(new EllipseParameter(new UnitPoint(0, 0), 2, 1, 0))
	{
	}

	public UcEllipsePropertyInputControl(IShapeParameter drawingObjectParameter)
		: base(new EllipseInputParam(drawingObjectParameter.CloneParameter() as EllipseParameter))
	{
		InitializeComponent();
		DialogHelper.ApplyLocalizedResources(this, "ucellipseinputcontrol");
		SetButtonEvents(ucButtonsControl);
	}

	private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
	{
		DataContext = this;
		FocusControl(txtCenterPointX, DispatcherPriority.Render);
	}
}
