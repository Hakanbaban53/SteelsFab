using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsCAM.CadCam.DrawingHelperForms;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcArcPropertyInputControl : UcDrawingPropertyInputControlBase
{
	private bool bool_0;

	public UcArcPropertyInputControl() : this(new ArcParameter(new UnitPoint(0, 0), 1, 0, 90))
	{
	}

	public UcArcPropertyInputControl(IShapeParameter drawingObjectParameter)
		: base((drawingObjectParameter is Arc3Parameter) ? new ArcInputParam((drawingObjectParameter as Arc3Parameter).GetArcParameter()) : new ArcInputParam(drawingObjectParameter.CloneParameter() as ArcParameter))
	{
		InitializeComponent();
		DialogHelper.ApplyLocalizedResources(this, "ucarcinputcontrol");
		SetButtonEvents(ucButtonsControl);
	}

	private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
	{
		DataContext = this;
		FocusControl(txtCenterPointX, DispatcherPriority.Render);
	}
}
