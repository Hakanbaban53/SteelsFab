using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsCAM.CadCam.DrawingHelperForms;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcRectanglePropertyInputControl : UcDrawingPropertyInputControlBase
{
	private bool bool_0;

	public UcRectanglePropertyInputControl() : this(new RectangleParameter(new UnitPoint(0, 0), 2, 1))
	{
	}

	public UcRectanglePropertyInputControl(IShapeParameter drawingObjectParameter)
		: base(new RectangleInputParam(drawingObjectParameter.CloneParameter() as RectangleParameter))
	{
		InitializeComponent();
		DialogHelper.ApplyLocalizedResources(this, "ucrectangleinputcontrol");
		SetButtonEvents(ucButtonsControl);
	}

	private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
	{
		DataContext = this;
		FocusControl(txtStartPointX, DispatcherPriority.Render);
	}
}
