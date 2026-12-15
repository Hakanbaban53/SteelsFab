using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsCAM.CadCam.DrawingHelperForms;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls;

public partial class UcLinePropertyInputControl : UcDrawingPropertyInputControlBase
{
	private bool bool_0;

	public UcLinePropertyInputControl() : this(new LineParameter(new UnitPoint(0, 0), new UnitPoint(1, 0)))
	{
	}

	public UcLinePropertyInputControl(IShapeParameter drawingObjectParameter)
		: base(new LineInputParam(drawingObjectParameter.CloneParameter() as LineParameter))
	{
		InitializeComponent();
		DialogHelper.ApplyLocalizedResources(this, "uclineinputcontrol");
		SetButtonEvents(ucButtonsControl);
		DataContext = this;
	}

	private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
	{
		FocusControl(txtStartPointX, DispatcherPriority.Render);
	}
}
