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

public partial class UcDrawLineInputControl : UcLineInputControlBase, IComponentConnector
{
	private bool bool_0;

	private UcDrawLineInputControl()
	{
		InitializeComponent();
	}

	public UcDrawLineInputControl(CommandEnums.CommandStatusExtended commandStatusExtended_0)
	{
		InitializeComponent();
		InitializeDrawingInputControl(CommandEnums.CommandStatusExtended.Step1);
		DataContext = this;
	}

	private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
	{
		txtStartPointX.Focus();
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
		if (key != Key.Return && key != Key.Return)
		{
			return;
		}
		switch (commandStatus)
		{
		case CommandEnums.CommandStatusExtended.Step2:
		{
			FrameworkElement focusedElement2 = GetFocusedElement();
			if (focusedElement2 != null)
			{
				if (focusedElement2.Equals(txtLength))
				{
					MoveFocus(txtLength, txtAngle, CanMoveFocusFromAngle(txtAngle));
				}
				else if (focusedElement2.Equals(txtAngle))
				{
					MoveFocus(txtAngle, null);
				}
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
			if (focusedElement.Equals(txtStartPointX))
			{
				MoveFocus(txtStartPointX, txtStartPointY, CanMoveFocusFromStartPointX(txtStartPointX));
				if (StartPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked)
				{
					MoveFocus(txtStartPointY, txtLength);
					StartPoint.SetPointYStatus(CommandEnums.InputPropertyStatus.Locked);
				}
			}
			else if (focusedElement.Equals(txtStartPointY))
			{
				MoveFocus(txtStartPointY, txtLength, CanMoveFocusFromStartPointY(txtStartPointY));
				if (StartPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked)
				{
					StartPoint.SetPointXStatus(CommandEnums.InputPropertyStatus.Locked);
				}
			}
			break;
		}
		}
	}

	public override void OnMouseLeftButtonDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject drawingObject)
	{
		StartPoint.SetPoint(mousePoint.XWhole, mousePoint.YWhole);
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
			if (drawingObject == null)
			{
				return mousePoint;
			}
			if (!(drawingObject.ShapeParam is LineParameter lineParameter))
			{
				return mousePoint;
			}
			if (Length.Status == CommandEnums.InputPropertyStatus.Locked && Angle.Status == CommandEnums.InputPropertyStatus.Locked)
			{
				mousePoint = HitUtil.LineEndpointFloating(StartPoint.Point, ConversionHelper.DegressToRadians(Angle.Value), Length.Value, bool_0: false);
			}
			else if (Length.Status == CommandEnums.InputPropertyStatus.Locked && Angle.Status == CommandEnums.InputPropertyStatus.Unlocked)
			{
				Angle.SetValue(LineHelper.LineAngle(StartPoint.Point, mousePoint));
				mousePoint = HitUtil.LineEndpointFloating(StartPoint.Point, ConversionHelper.DegressToRadians(Angle.Value), Length.Value, bool_0: false);
			}
			else if (Length.Status == CommandEnums.InputPropertyStatus.Unlocked && Angle.Status == CommandEnums.InputPropertyStatus.Locked)
			{
				Length.SetValue(PointHelper.Distance(StartPoint.Point, mousePoint));
				mousePoint = HitUtil.LineEndpointFloating(StartPoint.Point, ConversionHelper.DegressToRadians(Angle.Value), Length.Value, bool_0: false);
			}
			else
			{
				Length.SetValue(lineParameter.Length);
				Angle.SetValue(lineParameter.Angle);
			}
			break;
		case CommandEnums.CommandStatusExtended.None:
		case CommandEnums.CommandStatusExtended.Step1:
			StartPoint.SetPoint(mousePoint.XWhole, mousePoint.YWhole);
			mousePoint = StartPoint.Point;
			break;
		}
		SelectAllText(GetFocusedElement());
		return mousePoint;
	}

	public override bool CanStartOnKeyDown()
	{
		if (StartPoint.Status.XStatus != CommandEnums.InputPropertyStatus.Locked && StartPoint.Status.YStatus != CommandEnums.InputPropertyStatus.Locked)
		{
			return false;
		}
		return true;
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
		switch (commandStatus)
		{
		case CommandEnums.CommandStatusExtended.Step1:
			SetControlsVisibility(Visibility.Visible, txtStartPointX, txtStartPointY);
			break;
		case CommandEnums.CommandStatusExtended.Step2:
			method_0(Visibility.Visible);
			EnableDisableControls(false, txtStartPointX, txtStartPointY);
			SetFocus(txtLength);
			break;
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

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal Delegate method_1(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}
}
