using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcDrawRectangleInputControl : UcRectangleInputControlBase, IComponentConnector
{
	private bool bool_0;

	private UcDrawRectangleInputControl()
	{
		InitializeComponent();
	}

	public UcDrawRectangleInputControl(CommandEnums.CommandStatusExtended commandStatusExtended_0)
	{
		InitializeComponent();
		InitializeDrawingInputControl(commandStatusExtended_0);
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
		if (key != Key.Return && key != Key.Return)
		{
			return;
		}
		switch (commandStatus)
		{
		case CommandEnums.CommandStatusExtended.Step2:
		{
			FrameworkElement focusedElement2 = GetFocusedElement();
			if (focusedElement2 == null)
			{
				break;
			}
			if (focusedElement2.Equals(txtWidth))
			{
				MoveFocus(txtWidth, txtHeight, CanMoveFocusFromWidth(txtWidth));
				if (RectangleWidth.Status == CommandEnums.InputPropertyStatus.Locked)
				{
					MoveFocus(txtHeight, null);
					RectangleHeight.SetStatus(CommandEnums.InputPropertyStatus.Locked);
				}
			}
			else if (focusedElement2.Equals(txtHeight))
			{
				MoveFocus(txtHeight, null);
				if (RectangleHeight.Status == CommandEnums.InputPropertyStatus.Locked)
				{
					RectangleWidth.SetStatus(CommandEnums.InputPropertyStatus.Locked);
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
					MoveFocus(txtStartPointY, txtWidth);
					StartPoint.SetPointYStatus(CommandEnums.InputPropertyStatus.Locked);
				}
			}
			else if (focusedElement.Equals(txtStartPointY))
			{
				MoveFocus(txtStartPointY, txtWidth, CanMoveFocusFromStartPointY(txtStartPointY));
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
			if (!(drawingObject.ShapeParam is RectangleParameter rectangleParameter))
			{
				return mousePoint;
			}
			if (RectangleWidth.Status == CommandEnums.InputPropertyStatus.Locked && RectangleHeight.Status == CommandEnums.InputPropertyStatus.Locked)
			{
				mousePoint = new UnitPoint(StartPoint.Point.X + RectangleWidth.Value, StartPoint.Point.Y + RectangleHeight.Value);
			}
			else if (RectangleWidth.Status == CommandEnums.InputPropertyStatus.Locked && RectangleHeight.Status == CommandEnums.InputPropertyStatus.Unlocked)
			{
				mousePoint = new UnitPoint(StartPoint.Point.X + RectangleWidth.Value, mousePoint.Y);
				RectangleHeight.SetValue(StartPoint.Point.Y + Math.Abs(mousePoint.Y));
			}
			else if (RectangleWidth.Status == CommandEnums.InputPropertyStatus.Unlocked && RectangleHeight.Status == CommandEnums.InputPropertyStatus.Locked)
			{
				mousePoint = new UnitPoint(mousePoint.X, StartPoint.Point.Y + RectangleHeight.Value);
				RectangleWidth.SetValue(StartPoint.Point.X + Math.Abs(mousePoint.X));
			}
			else
			{
				RectangleWidth.SetValue(rectangleParameter.Width);
				RectangleHeight.SetValue(rectangleParameter.Height);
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
		if (RectangleWidth.Status != CommandEnums.InputPropertyStatus.Locked && RectangleHeight.Status != CommandEnums.InputPropertyStatus.Locked)
		{
			return false;
		}
		return true;
	}

	protected override void UpdateControl(CommandEnums.CommandStatusExtended commandStatus)
	{
		method_1(bool_1: true);
		method_0(Visibility.Collapsed);
		switch (commandStatus)
		{
		case CommandEnums.CommandStatusExtended.Step1:
			SetControlsVisibility(Visibility.Visible, txtStartPointX, txtStartPointY);
			SetFocus(txtStartPointX);
			break;
		case CommandEnums.CommandStatusExtended.Step2:
			method_0(Visibility.Visible);
			EnableDisableControls(false, txtStartPointX, txtStartPointY);
			SetFocus(txtWidth);
			break;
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
