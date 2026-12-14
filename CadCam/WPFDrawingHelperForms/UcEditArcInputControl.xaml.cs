using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcEditArcInputControl : UcArcInputControlBase, IComponentConnector
{
	private bool bool_0;

	[CompilerGenerated]
	private CommandEnums.CommandStatusExtended commandStatusExtended_0;

	private CommandEnums.CommandStatusExtended _CommandStatus
	{
		[CompilerGenerated]
		get
		{
			return commandStatusExtended_0;
		}
		[CompilerGenerated]
		set
		{
			commandStatusExtended_0 = value;
		}
	}

	private UcEditArcInputControl()
	{
		InitializeComponent();
	}

	public UcEditArcInputControl(CommandEnums.CommandStatusExtended commandStatusExtended_1)
	{
		InitializeComponent();
		InitializeDrawingInputControl(commandStatusExtended_1);
	}

	private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
	{
		DataContext = this;
		switch (_CommandStatus)
		{
		default:
			txtCenterPointX.Focus();
			break;
		case CommandEnums.CommandStatusExtended.Step2:
			txtRadius.Focus();
			break;
		case CommandEnums.CommandStatusExtended.Step3:
			txtStartAngle.Focus();
			break;
		case CommandEnums.CommandStatusExtended.Step4:
			txtEndAngle.Focus();
			break;
		}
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
			FrameworkElement focusedElement3 = GetFocusedElement();
			if (focusedElement3 != null && focusedElement3.Equals(txtRadius))
			{
				MoveFocus(txtRadius, txtStartAngle, CanMoveFocusFromRadius(txtRadius));
			}
			break;
		}
		case CommandEnums.CommandStatusExtended.Step3:
		{
			FrameworkElement focusedElement2 = GetFocusedElement();
			if (focusedElement2 != null && focusedElement2.Equals(txtStartAngle))
			{
				MoveFocus(txtStartAngle, txtEndAngle, CanMoveFocusFromStartAngle(txtStartAngle));
			}
			break;
		}
		case CommandEnums.CommandStatusExtended.Step4:
		{
			FrameworkElement focusedElement = GetFocusedElement();
			if (focusedElement != null && focusedElement.Equals(txtEndAngle))
			{
				OnEndAngleLostFocus(txtEndAngle);
			}
			break;
		}
		}
	}

	public override void OnMouseLeftButtonDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject drawingObject)
	{
		_CommandStatus = commandStatus;
		CenterPoint.SetPoint(mousePoint.X, mousePoint.Y);
		UpdateControl(commandStatus);
	}

	public override UnitPoint GetMousePoint(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject drawingObject)
	{
		if (drawingObject == null)
		{
			return mousePoint;
		}
		if (!(drawingObject.ShapeParam is ArcParameter arcParameter))
		{
			return mousePoint;
		}
		switch (commandStatus)
		{
		case CommandEnums.CommandStatusExtended.Step2:
			if (Radius.Status == CommandEnums.InputPropertyStatus.Locked)
			{
				mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(LineHelper.LineAngle(CenterPoint.Point, mousePoint)), Radius.Value, bool_0: false);
			}
			else
			{
				Radius.SetValue(arcParameter.Radius);
			}
			break;
		case CommandEnums.CommandStatusExtended.Step3:
			Radius.SetValue(arcParameter.Radius);
			if (StartAngle.Status == CommandEnums.InputPropertyStatus.Locked)
			{
				mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(StartAngle.Value), Radius.Value, bool_0: false);
				break;
			}
			StartAngle.SetValue(arcParameter.StartAngle);
			mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(LineHelper.LineAngle(CenterPoint.Point, mousePoint)), Radius.Value, bool_0: false);
			break;
		case CommandEnums.CommandStatusExtended.Step4:
			Radius.SetValue(arcParameter.Radius);
			if (EndAngle.Status == CommandEnums.InputPropertyStatus.Locked)
			{
				mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(EndAngle.Value), Radius.Value, bool_0: false);
				break;
			}
			EndAngle.SetValue(arcParameter.EndAngle);
			mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(LineHelper.LineAngle(CenterPoint.Point, mousePoint)), Radius.Value, bool_0: false);
			break;
		}
		SelectAllText(GetFocusedElement());
		return mousePoint;
	}

	public override bool CanCompleteOnKeyDown()
	{
		if (Radius.Status != CommandEnums.InputPropertyStatus.Locked && StartAngle.Status != CommandEnums.InputPropertyStatus.Locked && EndAngle.Status != CommandEnums.InputPropertyStatus.Locked)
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
		case CommandEnums.CommandStatusExtended.Step2:
			SetControlsVisibility(Visibility.Visible, txtRadius);
			EnableDisableControls(false, txtCenterPointX, txtCenterPointY);
			SetFocus(txtRadius);
			break;
		case CommandEnums.CommandStatusExtended.Step3:
			SetControlsVisibility(Visibility.Visible, txtStartAngle);
			EnableDisableControls(false, txtCenterPointX, txtCenterPointY, txtRadius);
			SetFocus(txtStartAngle);
			break;
		case CommandEnums.CommandStatusExtended.Step4:
			SetControlsVisibility(Visibility.Visible, txtEndAngle);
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
