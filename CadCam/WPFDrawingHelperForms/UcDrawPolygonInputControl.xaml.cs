using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcDrawPolygonInputControl : UcPolygonInputControlBase, IComponentConnector
{
	private bool bool_0;

	private UcDrawPolygonInputControl()
	{
		InitializeComponent();
	}

	public UcDrawPolygonInputControl(CommandEnums.CommandStatusExtended commandStatusExtended_0)
	{
		InitializeComponent();
		InitializeDrawingInputControl(commandStatusExtended_0);
		DataContext = this;
	}

	private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
	{
		txtSides.Focus();
	}

	private void txtCenterPointX_LostFocus(object sender, RoutedEventArgs e)
	{
		OnCenterPointXLostFocus(txtCenterPointX);
	}

	private void txtCenterPointY_LostFocus(object sender, RoutedEventArgs e)
	{
		OnCenterPointYLostFocus(txtCenterPointY);
	}

	private void txtRadius_LostFocus(object sender, RoutedEventArgs e)
	{
		OnRadiusLostFocus(txtRadius);
	}

	private void txtSides_LostFocus(object sender, RoutedEventArgs e)
	{
		OnSidesLostFocus(txtSides);
	}

	protected override void InitializeDrawingInputControl(CommandEnums.CommandStatusExtended commandStatus)
	{
		InitializeProperties();
		UpdateControl(commandStatus);
	}

	protected override void InitializeProperties()
	{
		if (CenterPoint == null)
		{
			CenterPoint = new UnitPointProperty(txtCenterPointX, txtCenterPointY);
		}
		else
		{
			CenterPoint.ResetStatus();
		}
		if (Radius == null)
		{
			Radius = new DoubleProperty(txtRadius);
		}
		else
		{
			Radius.ResetStatus();
		}
		if (Sides == null)
		{
			Sides = new IntProperty(txtSides);
			Sides.SetValue(6);
		}
		else
		{
			Sides.ResetStatus();
		}
	}

	public override void OnKeyDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject drawingObject, Key key)
	{
		if (key != Key.Return && key != Key.Return)
		{
			return;
		}
		switch (commandStatus)
		{
		case CommandEnums.CommandStatusExtended.Step2:
		{
			FrameworkElement focusedElement3 = GetFocusedElement();
			if (focusedElement3 == null)
			{
				break;
			}
			if (focusedElement3.Equals(txtCenterPointX))
			{
				MoveFocus(txtCenterPointX, txtCenterPointY, CanMoveFocusFromCenterPointX(txtCenterPointX));
				if (CenterPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked)
				{
					MoveFocus(txtCenterPointY, txtRadius);
					CenterPoint.SetPointYStatus(CommandEnums.InputPropertyStatus.Locked);
				}
			}
			else if (focusedElement3.Equals(txtCenterPointY))
			{
				MoveFocus(txtCenterPointY, txtRadius, CanMoveFocusFromCenterPointY(txtCenterPointY));
				if (CenterPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked)
				{
					CenterPoint.SetPointXStatus(CommandEnums.InputPropertyStatus.Locked);
				}
			}
			break;
		}
		case CommandEnums.CommandStatusExtended.Step3:
		{
			FrameworkElement focusedElement2 = GetFocusedElement();
			if (focusedElement2 != null && focusedElement2.Equals(txtRadius))
			{
				OnRadiusLostFocus(txtRadius);
			}
			break;
		}
		case CommandEnums.CommandStatusExtended.None:
		case CommandEnums.CommandStatusExtended.Step1:
		{
			FrameworkElement focusedElement = GetFocusedElement();
			if (focusedElement != null && focusedElement.Equals(txtSides) && IsValidSides(txtSides.Text.ConvertToInt32Safe()))
			{
				MoveFocus(txtSides, txtCenterPointX, bool_0: true);
				if (Sides.Status == CommandEnums.InputPropertyStatus.Locked)
				{
					commandStatus = CommandEnums.CommandStatusExtended.Step2;
					UpdateControl(CommandEnums.CommandStatusExtended.Step2);
				}
			}
			break;
		}
		}
	}

	public override void OnMouseLeftButtonDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject drawingObject)
	{
		CenterPoint.SetPoint(mousePoint.XWhole, mousePoint.YWhole);
		UpdateControl(commandStatus);
		if (drawingObject != null)
		{
			(drawingObject.ShapeParam as PolygonParameter).Sides = Sides.Value;
		}
	}

	public override void OnCompleteAndRepeateNew(CommandEnums.CommandStatusExtended commandStatus)
	{
		InitializeProperties();
		UpdateControl(commandStatus);
	}

	public override UnitPoint GetMousePoint(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject drawingObject)
	{
		switch (commandStatus)
		{
		case CommandEnums.CommandStatusExtended.Step2:
			CenterPoint.SetPoint(mousePoint.XWhole, mousePoint.YWhole);
			mousePoint = CenterPoint.Point;
			break;
		case CommandEnums.CommandStatusExtended.Step3:
			if (drawingObject == null)
			{
				return mousePoint;
			}
			if (!(drawingObject.ShapeParam is PolygonParameter polygonParameter))
			{
				return mousePoint;
			}
			if (Radius.Status == CommandEnums.InputPropertyStatus.Locked)
			{
				mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(LineHelper.LineAngle(CenterPoint.Point, mousePoint)), Radius.Value, bool_0: false);
			}
			else
			{
				Radius.SetValue(polygonParameter.Radius);
			}
			break;
		}
		SelectAllText(GetFocusedElement());
		return mousePoint;
	}

	public override bool CanStartOnMouseLeftButtonDown()
	{
		if (Sides.Status == CommandEnums.InputPropertyStatus.Locked)
		{
			return true;
		}
		return false;
	}

	public override bool CanStartOnKeyDown()
	{
		if (Sides.Status == CommandEnums.InputPropertyStatus.Locked && (CenterPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked || CenterPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked))
		{
			return true;
		}
		return false;
	}

	public override bool CanCompleteOnKeyDown()
	{
		if (Radius.Status == CommandEnums.InputPropertyStatus.Locked)
		{
			return true;
		}
		return false;
	}

	protected override void UpdateControl(CommandEnums.CommandStatusExtended commandStatus)
	{
		method_1(bool_1: true);
		method_0(Visibility.Collapsed);
		switch (commandStatus)
		{
		case CommandEnums.CommandStatusExtended.Step1:
			SetControlsVisibility(Visibility.Visible, txtSides);
			SetFocus(txtSides);
			break;
		case CommandEnums.CommandStatusExtended.Step2:
			SetControlsVisibility(Visibility.Visible, txtSides, txtCenterPointX, txtCenterPointY);
			EnableDisableControls(false, txtSides);
			SetFocus(txtCenterPointX);
			break;
		case CommandEnums.CommandStatusExtended.Step3:
			method_0(Visibility.Visible);
			EnableDisableControls(false, txtSides, txtCenterPointX, txtCenterPointY);
			SetFocus(txtRadius);
			break;
		}
	}

	private void method_0(Visibility visibility_0)
	{
		txtCenterPointX.Visibility = visibility_0;
		txtCenterPointY.Visibility = visibility_0;
		txtRadius.Visibility = visibility_0;
		txtSides.Visibility = visibility_0;
		Visibility = visibility_0;
	}

	private void method_1(bool bool_1)
	{
		txtCenterPointX.IsEnabled = bool_1;
		txtCenterPointY.IsEnabled = bool_1;
		txtRadius.IsEnabled = bool_1;
		txtSides.IsEnabled = bool_1;
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal Delegate method_2(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}
}
