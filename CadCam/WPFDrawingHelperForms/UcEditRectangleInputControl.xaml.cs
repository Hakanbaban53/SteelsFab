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

public partial class UcEditRectangleInputControl : UcRectangleInputControlBase, IComponentConnector
{
	private bool bool_0;

	private UcEditRectangleInputControl()
	{
		InitializeComponent();
	}

	public UcEditRectangleInputControl(CommandEnums.CommandStatusExtended commandStatusExtended_0)
	{
		InitializeComponent();
		InitializeDrawingInputControl(commandStatusExtended_0);
	}

	private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
	{
		DataContext = this;
		txtWidth.Focus();
	}

	private void txtStartPointX_LostFocus(object sender, RoutedEventArgs e)
	{
		OnStartPointXLostFocus(txtStartPointX);
	}

	private void txtStartPointY_LostFocus(object sender, RoutedEventArgs e)
	{
		OnStartPointYLostFocus(txtStartPointY);
	}

	private void txtWidth_LostFocus(object sender, RoutedEventArgs e)
	{
		OnLengthLostFocus(txtWidth);
	}

	private void txtHeight_LostFocus(object sender, RoutedEventArgs e)
	{
		OnWidthLostFocus(txtHeight);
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
		if (RectangleWidth == null)
		{
			RectangleWidth = new DoubleProperty(txtWidth);
		}
		else
		{
			RectangleWidth.ResetStatus();
		}
		if (RectangleHeight == null)
		{
			RectangleHeight = new DoubleProperty(txtHeight);
		}
		else
		{
			RectangleHeight.ResetStatus();
		}
	}

	public override void OnKeyDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject drawingObject, Key key)
	{
		if ((key != Key.Return && key != Key.Return) || commandStatus != CommandEnums.CommandStatusExtended.Step2)
		{
			return;
		}
		FrameworkElement focusedElement = GetFocusedElement();
		if (focusedElement == null)
		{
			return;
		}
		if (focusedElement.Equals(txtWidth))
		{
			MoveFocus(txtWidth, txtHeight, CanMoveFocusFromWidth(txtWidth));
			if (RectangleWidth.Status == CommandEnums.InputPropertyStatus.Locked)
			{
				MoveFocus(txtHeight, null);
				RectangleHeight.SetStatus(CommandEnums.InputPropertyStatus.Locked);
			}
		}
		else if (focusedElement.Equals(txtHeight))
		{
			OnWidthLostFocus(txtHeight);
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
			if (!(drawingObject.ShapeParam is RectangleParameter rectangleParameter))
			{
				return mousePoint;
			}
			if (RectangleWidth.Status == CommandEnums.InputPropertyStatus.Locked && RectangleHeight.Status == CommandEnums.InputPropertyStatus.Locked)
			{
				UnitPoint unitPoint = HitUtil.LineEndpointFloating(StartPoint.Point, ConversionHelper.DegressToRadians(LineHelper.LineAngle(StartPoint.Point, new UnitPoint(mousePoint.X, StartPoint.Point.Y))), RectangleWidth.Value, bool_0: false);
				UnitPoint unitPoint2 = HitUtil.LineEndpointFloating(StartPoint.Point, ConversionHelper.DegressToRadians(LineHelper.LineAngle(StartPoint.Point, new UnitPoint(StartPoint.Point.X, mousePoint.Y))), RectangleHeight.Value, bool_0: false);
				mousePoint = new UnitPoint(unitPoint.X, unitPoint2.Y);
			}
			else if (RectangleWidth.Status == CommandEnums.InputPropertyStatus.Locked && RectangleHeight.Status == CommandEnums.InputPropertyStatus.Unlocked)
			{
				mousePoint = new UnitPoint(HitUtil.LineEndpointFloating(StartPoint.Point, ConversionHelper.DegressToRadians(LineHelper.LineAngle(StartPoint.Point, new UnitPoint(mousePoint.X, StartPoint.Point.Y))), RectangleWidth.Value, bool_0: false).X, mousePoint.Y);
				RectangleHeight.SetValue(Math.Abs(StartPoint.Point.Y - mousePoint.Y));
			}
			else if (RectangleWidth.Status == CommandEnums.InputPropertyStatus.Unlocked && RectangleHeight.Status == CommandEnums.InputPropertyStatus.Locked)
			{
				UnitPoint unitPoint3 = HitUtil.LineEndpointFloating(StartPoint.Point, ConversionHelper.DegressToRadians(LineHelper.LineAngle(StartPoint.Point, new UnitPoint(StartPoint.Point.X, mousePoint.Y))), RectangleHeight.Value, bool_0: false);
				mousePoint = new UnitPoint(mousePoint.X, unitPoint3.Y);
				RectangleWidth.SetValue(Math.Abs(StartPoint.Point.X - mousePoint.X));
			}
			else
			{
				RectangleWidth.SetValue(rectangleParameter.Width);
				RectangleHeight.SetValue(rectangleParameter.Height);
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
		if (RectangleWidth.Status != CommandEnums.InputPropertyStatus.Locked && RectangleHeight.Status != CommandEnums.InputPropertyStatus.Locked)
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
			SetControlsVisibility(Visibility.Visible, txtWidth, txtHeight);
			EnableDisableControls(false, txtStartPointX, txtStartPointY);
			SetFocus(txtWidth);
		}
	}

	private void method_0(Visibility visibility_0)
	{
		txtStartPointX.Visibility = visibility_0;
		txtStartPointY.Visibility = visibility_0;
		txtWidth.Visibility = visibility_0;
		txtHeight.Visibility = visibility_0;
		Visibility = visibility_0;
	}

	private void method_1(bool bool_1)
	{
		txtStartPointX.IsEnabled = bool_1;
		txtStartPointY.IsEnabled = bool_1;
		txtWidth.IsEnabled = bool_1;
		txtHeight.IsEnabled = bool_1;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate method_2(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}
}
