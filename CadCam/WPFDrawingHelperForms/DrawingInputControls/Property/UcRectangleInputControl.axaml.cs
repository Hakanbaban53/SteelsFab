using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsCAM.CadCam.DrawingHelperForms.InputParamClasses;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Property;

public partial class UcRectangleInputControl : UcDrawingPropertyInputControlBase
{
	private bool bool_0;

	public UcRectangleInputControl()
	{
	}

	public UcRectangleInputControl(RectangleInputParameter drawingObjectParameter)
		: base(drawingObjectParameter)
	{
		InitializeComponent();
		DialogHelper.ApplyLocalizedResources(this, "ucrectangleinputcontrol");
		DataContext = this;
		ShapeType = CommonEnums.eShape.Rectangle;
	}

	private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
	{
		DataContext = this;
		FocusControl(txtStartPointX, DispatcherPriority.Render);
	}
}
