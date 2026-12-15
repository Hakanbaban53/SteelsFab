using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsCAM.CadCam.DrawingHelperForms;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcPointPropertyInputControl : UcDrawingPropertyInputControlBase
{
	private bool bool_0;

	public UcPointPropertyInputControl() : this(new PointParameter())
	{
	}

	public UcPointPropertyInputControl(IShapeParameter drawingObjectParameter)
		: base(new PointInputParam(drawingObjectParameter.CloneParameter() as PointParameter))
	{
		InitializeComponent();
		DialogHelper.ApplyLocalizedResources(this, "ucpointinputcontrol");
		SetButtonEvents(ucButtonsControl);
	}

	private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
	{
		DataContext = this;
		FocusControl(txtCenterPointX, DispatcherPriority.Render);
	}
}
