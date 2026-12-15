using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsCAM.CadCam.DrawingHelperForms;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcCirclePropertyInputControl : UcDrawingPropertyInputControlBase
{
	private bool bool_0;

	public UcCirclePropertyInputControl() : this(new CircleParameter(new UnitPoint(0, 0), 1))
	{
	}

	public UcCirclePropertyInputControl(IShapeParameter drawingObjectParameter)
		: base(new CircleInputParam(drawingObjectParameter.CloneParameter() as CircleParameter))
	{
		InitializeComponent();
		DialogHelper.ApplyLocalizedResources(this, "uccircleinputcontrol");
		SetButtonEvents(ucButtonsControl);
	}

	private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
	{
		DataContext = this;
		FocusControl(txtCenterPointX, DispatcherPriority.Render);
	}
}
