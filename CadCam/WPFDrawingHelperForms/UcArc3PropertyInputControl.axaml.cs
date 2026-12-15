using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsCAM.CadCam.DrawingHelperForms;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcArc3PropertyInputControl : UcDrawingPropertyInputControlBase
{
	private bool bool_0;

	public UcArc3PropertyInputControl() : this(new Arc3Parameter(default, new UnitPoint(0, 0), 1, 0, 90, default))
	{
	}

	public UcArc3PropertyInputControl(IShapeParameter drawingObjectParameter)
		: base(new Arc3InputParam(drawingObjectParameter.CloneParameter() as Arc3Parameter))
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
