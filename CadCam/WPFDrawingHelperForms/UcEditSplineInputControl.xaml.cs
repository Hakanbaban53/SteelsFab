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

public partial class UcEditSplineInputControl : UcSplineInputControlBase, IComponentConnector
{
	private bool bool_0;

	private UcEditSplineInputControl()
	{
		InitializeComponent();
	}

	public UcEditSplineInputControl(CommandEnums.CommandStatusExtended commandStatusExtended_0)
	{
		InitializeComponent();
		InitializeDrawingInputControl(commandStatusExtended_0);
	}

	private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
	{
		DataContext = this;
		txtLength.Focus();
	}

	private void txtStartPointX_LostFocus(object sender, RoutedEventArgs e)
	{
		OnStartPointXLostFocus(txtStartPointX);
	}

	private void txtStartPointY_LostFocus(object sender, RoutedEventArgs e)
	{
		OnStartPointYLostFocus(txtStartPointY);
	}

	private void txtLength_LostFocus(object sender, RoutedEventArgs e)
	{
		OnLengthLostFocus(txtLength);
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
		if (StartPoint == null)
		{
			StartPoint = new UnitPointProperty(txtStartPointX, txtStartPointY);
		}
		else
		{
			StartPoint.ResetStatus();
		}
		if (Length == null)
		{
			Length = new DoubleProperty(txtLength);
		}
		else
		{
			Length.ResetStatus();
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
		if ((key != Key.Return && key != Key.Return) || commandStatus != CommandEnums.CommandStatusExtended.Step2)
		{
			return;
		}
		FrameworkElement focusedElement = GetFocusedElement();
		if (focusedElement != null)
		{
			if (focusedElement.Equals(txtLength))
			{
				MoveFocus(txtLength, txtAngle, CanMoveFocusFromLength(txtLength));
			}
			else if (focusedElement.Equals(txtAngle))
			{
				OnAngleLostFocus(txtAngle);
			}
		}
	}

	public override void OnMouseLeftButtonDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject drawingObject)
	{
		StartPoint.SetPoint(mousePoint.X, mousePoint.Y);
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
			if (Length.Status == CommandEnums.InputPropertyStatus.Locked && Angle.Status == CommandEnums.InputPropertyStatus.Locked)
			{
				mousePoint = HitUtil.LineEndpointFloating(StartPoint.Point, ConversionHelper.DegressToRadians(Angle.Value), Length.Value, bool_0: false);
			}
			else if (Length.Status == CommandEnums.InputPropertyStatus.Locked && Angle.Status == CommandEnums.InputPropertyStatus.Unlocked)
			{
				mousePoint = HitUtil.LineEndpointFloating(StartPoint.Point, ConversionHelper.DegressToRadians(Angle.Value), Length.Value, bool_0: false);
				Angle.SetValue(LineHelper.LineAngle(StartPoint.Point, mousePoint));
			}
			else if (Length.Status == CommandEnums.InputPropertyStatus.Unlocked && Angle.Status == CommandEnums.InputPropertyStatus.Locked)
			{
				mousePoint = HitUtil.LineEndpointFloating(StartPoint.Point, ConversionHelper.DegressToRadians(Angle.Value), Length.Value, bool_0: false);
				Length.SetValue(PointHelper.Distance(StartPoint.Point, mousePoint));
			}
			else
			{
				Angle.SetValue(LineHelper.LineAngle(StartPoint.Point, mousePoint));
				Length.SetValue(PointHelper.Distance(StartPoint.Point, mousePoint));
			}
			break;
		case CommandEnums.CommandStatusExtended.None:
		case CommandEnums.CommandStatusExtended.Step1:
			StartPoint.SetPoint(mousePoint.X, mousePoint.Y);
			mousePoint = StartPoint.Point;
			break;
		}
		SelectAllText(GetFocusedElement());
		return mousePoint;
	}

	public override bool CanCompleteOnKeyDown()
	{
		if (Length.Status != CommandEnums.InputPropertyStatus.Locked && Angle.Status != CommandEnums.InputPropertyStatus.Locked)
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
			SetControlsVisibility(Visibility.Visible, txtLength, txtAngle);
			EnableDisableControls(false, txtStartPointX, txtStartPointY);
			SetFocus(txtLength);
		}
	}

	private void method_0(Visibility visibility_0)
	{
		txtStartPointX.Visibility = visibility_0;
		txtStartPointY.Visibility = visibility_0;
		txtLength.Visibility = visibility_0;
		txtAngle.Visibility = visibility_0;
		Visibility = visibility_0;
	}

	private void method_1(bool bool_1)
	{
		txtStartPointX.IsEnabled = bool_1;
		txtStartPointY.IsEnabled = bool_1;
		txtLength.IsEnabled = bool_1;
		txtAngle.IsEnabled = bool_1;
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal Delegate method_2(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}
}
