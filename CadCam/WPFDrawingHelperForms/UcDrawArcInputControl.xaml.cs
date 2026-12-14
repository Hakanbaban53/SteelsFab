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

public partial class UcDrawArcInputControl : UcArcInputControlBase, IComponentConnector
{
	private bool bool_0;

	private UcDrawArcInputControl()
	{
		InitializeComponent();
	}

	public UcDrawArcInputControl(CommandEnums.CommandStatusExtended commandStatusExtended_0)
	{
		InitializeComponent();
		InitializeDrawingInputControl(commandStatusExtended_0);
	}

	private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
	{
		DataContext = this;
		txtCenterPointX.Focus();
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

	private void txtStartAngle_LostFocus(object sender, RoutedEventArgs e)
	{
		OnStartAngleLostFocus(txtStartAngle);
	}

	private void txtEndAngle_LostFocus(object sender, RoutedEventArgs e)
	{
		OnEndAngleLostFocus(txtEndAngle);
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
		if (StartAngle == null)
		{
			StartAngle = new DoubleProperty(txtStartAngle);
		}
		else
		{
			StartAngle.ResetStatus();
		}
		if (EndAngle == null)
		{
			EndAngle = new DoubleProperty(txtEndAngle);
		}
		else
		{
			EndAngle.ResetStatus();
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
			FrameworkElement focusedElement2 = GetFocusedElement();
			if (focusedElement2 != null && focusedElement2.Equals(txtRadius))
			{
				MoveFocus(txtRadius, txtStartAngle, CanMoveFocusFromRadius(txtRadius));
			}
			break;
		}
		case CommandEnums.CommandStatusExtended.Step3:
		{
			FrameworkElement focusedElement3 = GetFocusedElement();
			if (focusedElement3 != null && focusedElement3.Equals(txtStartAngle))
			{
				MoveFocus(txtStartAngle, txtEndAngle, CanMoveFocusFromStartAngle(txtStartAngle));
			}
			break;
		}
		case CommandEnums.CommandStatusExtended.Step4:
		{
			FrameworkElement focusedElement4 = GetFocusedElement();
			if (focusedElement4 != null && focusedElement4.Equals(txtEndAngle))
			{
				OnEndAngleLostFocus(txtEndAngle);
			}
			break;
		}
		case CommandEnums.CommandStatusExtended.None:
		case CommandEnums.CommandStatusExtended.Step1:
		{
			FrameworkElement focusedElement = GetFocusedElement();
			if (focusedElement == null)
			{
				break;
			}
			if (focusedElement.Equals(txtCenterPointX))
			{
				MoveFocus(txtCenterPointX, txtCenterPointY, CanMoveFocusFromCenterPointX(txtCenterPointX));
				if (CenterPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked)
				{
					MoveFocus(txtCenterPointY, txtRadius);
					CenterPoint.SetPointYStatus(CommandEnums.InputPropertyStatus.Locked);
				}
			}
			else if (focusedElement.Equals(txtCenterPointY))
			{
				MoveFocus(txtCenterPointY, txtRadius, CanMoveFocusFromCenterPointY(txtCenterPointY));
				if (CenterPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked)
				{
					CenterPoint.SetPointXStatus(CommandEnums.InputPropertyStatus.Locked);
				}
			}
			break;
		}
		}
	}

	public override void OnMouseLeftButtonDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject drawingObject)
	{
		switch (commandStatus)
		{
		case CommandEnums.CommandStatusExtended.Step2:
			(drawingObject.ShapeParam as ArcParameter).Radius = Radius.Value;
			break;
		case CommandEnums.CommandStatusExtended.Step3:
			(drawingObject.ShapeParam as ArcParameter).StartPoint = GetStartPoint();
			break;
		case CommandEnums.CommandStatusExtended.Step4:
			(drawingObject.ShapeParam as ArcParameter).EndPoint = GetEndPoint();
			break;
		case CommandEnums.CommandStatusExtended.None:
		case CommandEnums.CommandStatusExtended.Step1:
			CenterPoint.SetPoint(mousePoint.XWhole, mousePoint.YWhole);
			break;
		}
		UpdateControl(commandStatus);
	}

	public override void OnContinue(CommandEnums.CommandStatusExtended commandStatus)
	{
		UpdateControl(commandStatus);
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
			if (drawingObject == null)
			{
				return mousePoint;
			}
			if (!(drawingObject.ShapeParam is ArcParameter arcParameter3))
			{
				return mousePoint;
			}
			if (Radius.Status == CommandEnums.InputPropertyStatus.Locked)
			{
				mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(LineHelper.LineAngle(CenterPoint.Point, mousePoint)), Radius.Value, bool_0: false);
			}
			else
			{
				Radius.SetValue(arcParameter3.Radius);
			}
			break;
		case CommandEnums.CommandStatusExtended.Step3:
			if (drawingObject == null)
			{
				return mousePoint;
			}
			if (!(drawingObject.ShapeParam is ArcParameter arcParameter2))
			{
				return mousePoint;
			}
			if (StartAngle.Status == CommandEnums.InputPropertyStatus.Locked)
			{
				mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(StartAngle.Value), Radius.Value, bool_0: false);
			}
			else
			{
				StartAngle.SetValue(arcParameter2.StartAngle);
			}
			break;
		case CommandEnums.CommandStatusExtended.Step4:
			if (drawingObject == null)
			{
				return mousePoint;
			}
			if (!(drawingObject.ShapeParam is ArcParameter arcParameter))
			{
				return mousePoint;
			}
			if (EndAngle.Status == CommandEnums.InputPropertyStatus.Locked)
			{
				mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(EndAngle.Value), Radius.Value, bool_0: false);
			}
			else
			{
				EndAngle.SetValue(arcParameter.EndAngle);
			}
			break;
		case CommandEnums.CommandStatusExtended.None:
		case CommandEnums.CommandStatusExtended.Step1:
			CenterPoint.SetPoint(mousePoint.XWhole, mousePoint.YWhole);
			mousePoint = CenterPoint.Point;
			break;
		}
		SelectAllText(GetFocusedElement());
		return mousePoint;
	}

	public override bool CanStartOnKeyDown()
	{
		if (CenterPoint.Status.XStatus != CommandEnums.InputPropertyStatus.Locked && CenterPoint.Status.YStatus != CommandEnums.InputPropertyStatus.Locked)
		{
			return false;
		}
		return true;
	}

	public override bool CanContinueOnKeyDown(CommandEnums.CommandStatusExtended commandStatus)
	{
		switch (commandStatus)
		{
		case CommandEnums.CommandStatusExtended.Step2:
			if (Radius.Status == CommandEnums.InputPropertyStatus.Locked)
			{
				return true;
			}
			break;
		case CommandEnums.CommandStatusExtended.Step3:
			if (StartAngle.Status == CommandEnums.InputPropertyStatus.Locked)
			{
				return true;
			}
			break;
		}
		return false;
	}

	public override bool CanCompleteOnKeyDown()
	{
		if (EndAngle.Status == CommandEnums.InputPropertyStatus.Locked)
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
			SetControlsVisibility(Visibility.Visible, txtCenterPointX, txtCenterPointY);
			SetFocus(txtCenterPointX);
			break;
		case CommandEnums.CommandStatusExtended.Step2:
			SetControlsVisibility(Visibility.Visible, txtCenterPointX, txtCenterPointY, txtRadius);
			EnableDisableControls(false, txtCenterPointX, txtCenterPointY);
			SetFocus(txtRadius);
			break;
		case CommandEnums.CommandStatusExtended.Step3:
			SetControlsVisibility(Visibility.Visible, txtCenterPointX, txtCenterPointY, txtRadius, txtStartAngle);
			EnableDisableControls(false, txtCenterPointX, txtCenterPointY, txtRadius);
			SetFocus(txtStartAngle);
			break;
		case CommandEnums.CommandStatusExtended.Step4:
			method_0(Visibility.Visible);
			EnableDisableControls(false, txtCenterPointX, txtCenterPointY, txtRadius, txtStartAngle);
			SetFocus(txtEndAngle);
			break;
		}
	}

	private void method_0(Visibility visibility_0)
	{
		txtCenterPointX.Visibility = visibility_0;
		txtCenterPointY.Visibility = visibility_0;
		txtRadius.Visibility = visibility_0;
		txtStartAngle.Visibility = visibility_0;
		txtEndAngle.Visibility = visibility_0;
		Visibility = visibility_0;
	}

	private void method_1(bool bool_1)
	{
		txtCenterPointX.IsEnabled = bool_1;
		txtCenterPointY.IsEnabled = bool_1;
		txtRadius.IsEnabled = bool_1;
		txtStartAngle.IsEnabled = bool_1;
		txtEndAngle.IsEnabled = bool_1;
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal Delegate method_2(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}
}
