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

public partial class UcEditCircleInputControl : UcCircleInputControlBase, IComponentConnector
{
	private bool bool_0;

	private UcEditCircleInputControl()
	{
		InitializeComponent();
	}

	public UcEditCircleInputControl(CommandEnums.CommandStatusExtended commandStatusExtended_0)
	{
		InitializeComponent();
		InitializeDrawingInputControl(commandStatusExtended_0);
	}

	private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
	{
		DataContext = this;
		txtDiameter.Focus();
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

	private void txtDiameter_LostFocus(object sender, RoutedEventArgs e)
	{
		OnDiameterLostFocus(txtDiameter);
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
		if (Diameter == null)
		{
			Diameter = new DoubleProperty(txtDiameter);
		}
		else
		{
			Diameter.ResetStatus();
		}
	}

	public override void OnKeyDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject drawingObject, Key key)
	{
		if ((key != Key.Return && key != Key.Return) || commandStatus != CommandEnums.CommandStatusExtended.Step2)
		{
			return;
		}
		FrameworkElement focusedElement = GetFocusedElement();
		if (focusedElement != null)
		{
			if (focusedElement.Equals(txtDiameter))
			{
				MoveFocus(txtDiameter, txtRadius, CanMoveFocusFromDiameter(txtDiameter));
			}
			else if (focusedElement.Equals(txtRadius))
			{
				OnRadiusLostFocus(txtRadius);
			}
		}
	}

	public override void OnMouseLeftButtonDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject drawingObject)
	{
		CenterPoint.SetPoint(mousePoint.X, mousePoint.Y);
		UpdateControl(commandStatus);
	}

	public override UnitPoint GetMousePoint(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject drawingObject)
	{
		switch (commandStatus)
		{
		case CommandEnums.CommandStatusExtended.Step2:
			if (drawingObject == null)
			{
				return mousePoint;
			}
			if (!(drawingObject.ShapeParam is CircleParameter circleParameter))
			{
				return mousePoint;
			}
			if (Radius.Status == CommandEnums.InputPropertyStatus.Locked)
			{
				mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(LineHelper.LineAngle(CenterPoint.Point, mousePoint)), Radius.Value, bool_0: false);
				break;
			}
			Radius.SetValue(circleParameter.Radius);
			Diameter.SetValue(Radius.Value * 2.0);
			break;
		case CommandEnums.CommandStatusExtended.None:
		case CommandEnums.CommandStatusExtended.Step1:
			CenterPoint.SetPoint(mousePoint.X, mousePoint.Y);
			mousePoint = CenterPoint.Point;
			break;
		}
		SelectAllText(GetFocusedElement());
		return mousePoint;
	}

	public override bool CanCompleteOnKeyDown()
	{
		if (Radius.Status != CommandEnums.InputPropertyStatus.Locked && Diameter.Status != CommandEnums.InputPropertyStatus.Locked)
		{
			return false;
		}
		return true;
	}

	protected override void UpdateControl(CommandEnums.CommandStatusExtended commandStatus)
	{
		method_0(Visibility.Collapsed);
		if (commandStatus == CommandEnums.CommandStatusExtended.Step2)
		{
			SetControlsVisibility(Visibility.Visible, txtDiameter, txtRadius);
			EnableDisableControls(false, txtCenterPointX, txtCenterPointY);
			SetFocus(txtDiameter);
		}
	}

	private void method_0(Visibility visibility_0)
	{
		txtCenterPointX.Visibility = visibility_0;
		txtCenterPointY.Visibility = visibility_0;
		txtRadius.Visibility = visibility_0;
		txtDiameter.Visibility = visibility_0;
		Visibility = visibility_0;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate method_1(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}
}
