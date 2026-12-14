using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls;

public partial class UcRotateInputControl : UcRotateInputControlBase, IComponentConnector
{
	private bool bool_0;

	private UcRotateInputControl()
	{
		InitializeComponent();
	}

	public UcRotateInputControl(CommandEnums.CommandStatusExtended commandStatusExtended_0)
	{
		InitializeComponent();
		InitializeDrawingInputControl(CommandEnums.CommandStatusExtended.Step1);
	}

	private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
	{
		DataContext = this;
		txtReferencePointX.Focus();
	}

	private void txtReferencePointX_LostFocus(object sender, RoutedEventArgs e)
	{
		OnReferencePointXLostFocus(txtReferencePointX);
	}

	private void txtReferencePointY_LostFocus(object sender, RoutedEventArgs e)
	{
		OnReferencePointYLostFocus(txtReferencePointY);
	}

	private void txtAngle_LostFocus(object sender, RoutedEventArgs e)
	{
		OnAngleLostFocus(txtAngle);
	}

	protected override void InitializeDrawingInputControl(CommandEnums.CommandStatusExtended commandStatus)
	{
		InitializeProperties();
		UpdateControl(commandStatus);
	}

	protected override void InitializeProperties()
	{
		if (ReferencePoint == null)
		{
			ReferencePoint = new UnitPointProperty(txtReferencePointX, txtReferencePointY);
		}
		else
		{
			ReferencePoint.ResetStatus();
		}
		if (Angle == null)
		{
			Angle = new DoubleProperty(txtAngle);
		}
		else
		{
			Angle.ResetStatus();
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
			if (focusedElement2 != null && focusedElement2.Equals(txtAngle))
			{
				OnAngleLostFocus(txtAngle);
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
			if (focusedElement.Equals(txtReferencePointX))
			{
				MoveFocus(txtReferencePointX, txtReferencePointY, CanMoveFocusFromReferencePointX(txtReferencePointX));
				if (ReferencePoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked)
				{
					MoveFocus(txtReferencePointY, txtAngle);
					ReferencePoint.SetPointYStatus(CommandEnums.InputPropertyStatus.Locked);
				}
			}
			else if (focusedElement.Equals(txtReferencePointY))
			{
				MoveFocus(txtReferencePointY, txtAngle, CanMoveFocusFromReferencePointY(txtReferencePointY));
				if (ReferencePoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked)
				{
					ReferencePoint.SetPointXStatus(CommandEnums.InputPropertyStatus.Locked);
				}
			}
			break;
		}
		}
	}

	public override void OnMouseLeftButtonDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject drawingObject)
	{
		ReferencePoint.SetPoint(mousePoint.X, mousePoint.Y);
		UpdateControl(commandStatus);
	}

	public override void OnCompleteAndRepeate(CommandEnums.CommandStatusExtended commandStatus)
	{
		InitializeProperties();
		UpdateControl(commandStatus);
	}

	public override UnitPoint GetMousePoint(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject drawingObject)
	{
		switch (commandStatus)
		{
		case CommandEnums.CommandStatusExtended.Step2:
			if (Angle.Status == CommandEnums.InputPropertyStatus.Locked)
			{
				mousePoint = HitUtil.LineEndpointFloating(ReferencePoint.Point, ConversionHelper.DegressToRadians(Angle.Value), PointHelper.Distance(ReferencePoint.Point, mousePoint), bool_0: false);
			}
			else
			{
				Angle.SetValue(LineHelper.LineAngle(ReferencePoint.Point, mousePoint).Round(0));
			}
			break;
		case CommandEnums.CommandStatusExtended.None:
		case CommandEnums.CommandStatusExtended.Step1:
			ReferencePoint.SetPoint(mousePoint.X, mousePoint.Y);
			mousePoint = ReferencePoint.Point;
			break;
		}
		SelectAllText(GetFocusedElement());
		return mousePoint;
	}

	public override bool CanStartOnKeyDown()
	{
		if (ReferencePoint.Status.XStatus != CommandEnums.InputPropertyStatus.Locked && ReferencePoint.Status.YStatus != CommandEnums.InputPropertyStatus.Locked)
		{
			return false;
		}
		return true;
	}

	public override bool CanCompleteOnKeyDown()
	{
		if (Angle.Status == CommandEnums.InputPropertyStatus.Locked)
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
			SetControlsVisibility(Visibility.Visible, txtReferencePointX, txtReferencePointY);
			SetFocus(txtReferencePointX);
			break;
		case CommandEnums.CommandStatusExtended.Step2:
			method_0(Visibility.Visible);
			EnableDisableControls(false, txtReferencePointX, txtReferencePointY);
			SetFocus(txtAngle);
			break;
		}
	}

	private void method_0(Visibility visibility_0)
	{
		txtReferencePointX.Visibility = visibility_0;
		txtReferencePointY.Visibility = visibility_0;
		txtAngle.Visibility = visibility_0;
		Visibility = visibility_0;
	}

	private void method_1(bool bool_1)
	{
		txtReferencePointX.IsEnabled = bool_1;
		txtReferencePointY.IsEnabled = bool_1;
		txtAngle.IsEnabled = bool_1;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate method_2(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}
}
