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

public partial class UcDrawEllipseInputControl : UcEllipseInputControlBase, IComponentConnector
{
	private bool bool_0;

	private UcDrawEllipseInputControl()
	{
		InitializeComponent();
	}

	public UcDrawEllipseInputControl(CommandEnums.CommandStatusExtended commandStatusExtended_0)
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

	private void txtXRadius_LostFocus(object sender, RoutedEventArgs e)
	{
		OnXRadiusLostFocus(txtXRadius);
	}

	private void txtYRadius_LostFocus(object sender, RoutedEventArgs e)
	{
		OnYRadiusLostFocus(txtYRadius);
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
		if (XRadius == null)
		{
			XRadius = new DoubleProperty(txtXRadius);
		}
		else
		{
			XRadius.ResetStatus();
		}
		if (YRadius == null)
		{
			YRadius = new DoubleProperty(txtYRadius);
		}
		else
		{
			YRadius.ResetStatus();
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
			if (focusedElement2 != null && focusedElement2.Equals(txtYRadius))
			{
				MoveFocus(txtYRadius, txtXRadius, CanMoveFocusFromYRadius(txtYRadius));
			}
			break;
		}
		case CommandEnums.CommandStatusExtended.Step3:
		{
			FrameworkElement focusedElement3 = GetFocusedElement();
			if (focusedElement3 != null && focusedElement3.Equals(txtXRadius))
			{
				OnXRadiusLostFocus(txtXRadius);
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
					MoveFocus(txtCenterPointY, txtYRadius);
					CenterPoint.SetPointYStatus(CommandEnums.InputPropertyStatus.Locked);
				}
			}
			else if (focusedElement.Equals(txtCenterPointY))
			{
				MoveFocus(txtCenterPointY, txtYRadius, CanMoveFocusFromCenterPointY(txtCenterPointY));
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
		if (commandStatus == CommandEnums.CommandStatusExtended.Step1)
		{
			CenterPoint.SetPoint(mousePoint.XWhole, mousePoint.YWhole);
		}
		UpdateControl(commandStatus);
		if (drawingObject != null)
		{
			EllipseParameter ellipseParameter = drawingObject.ShapeParam as EllipseParameter;
			ellipseParameter.YRadius = GetRadius(YRadius.Value);
			ellipseParameter.XRadius = GetRadius(XRadius.Value);
		}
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
			if (!(drawingObject.ShapeParam is EllipseParameter ellipseParameter2))
			{
				return mousePoint;
			}
			if (YRadius.Status == CommandEnums.InputPropertyStatus.Locked)
			{
				XRadius.SetValue(GetDiameter(PointHelper.Distance(CenterPoint.Point, mousePoint)));
				mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(LineHelper.LineAngle(CenterPoint.Point, mousePoint)), GetRadius(YRadius.Value), bool_0: false);
			}
			else
			{
				YRadius.SetValue(GetDiameter(ellipseParameter2.YRadius));
			}
			break;
		case CommandEnums.CommandStatusExtended.Step3:
			if (drawingObject == null)
			{
				return mousePoint;
			}
			if (!(drawingObject.ShapeParam is EllipseParameter ellipseParameter))
			{
				return mousePoint;
			}
			if (XRadius.Status == CommandEnums.InputPropertyStatus.Locked)
			{
				mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(LineHelper.LineAngle(CenterPoint.Point, mousePoint)), GetRadius(XRadius.Value), bool_0: false);
			}
			else
			{
				XRadius.SetValue(GetDiameter(ellipseParameter.XRadius));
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
		if (commandStatus == CommandEnums.CommandStatusExtended.Step2 && YRadius.Status == CommandEnums.InputPropertyStatus.Locked)
		{
			return true;
		}
		return false;
	}

	public override bool CanCompleteOnKeyDown()
	{
		if (XRadius.Status == CommandEnums.InputPropertyStatus.Locked)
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
			SetControlsVisibility(Visibility.Visible, txtCenterPointX, txtCenterPointY, txtYRadius);
			EnableDisableControls(false, txtCenterPointX, txtCenterPointY);
			SetFocus(txtYRadius);
			break;
		case CommandEnums.CommandStatusExtended.Step3:
			method_0(Visibility.Visible);
			EnableDisableControls(false, txtCenterPointX, txtCenterPointY, txtYRadius);
			SetFocus(txtXRadius);
			break;
		}
	}

	private void method_0(Visibility visibility_0)
	{
		txtCenterPointX.Visibility = visibility_0;
		txtCenterPointY.Visibility = visibility_0;
		txtXRadius.Visibility = visibility_0;
		txtYRadius.Visibility = visibility_0;
		Visibility = visibility_0;
	}

	private void method_1(bool bool_1)
	{
		txtCenterPointX.IsEnabled = bool_1;
		txtCenterPointY.IsEnabled = bool_1;
		txtXRadius.IsEnabled = bool_1;
		txtYRadius.IsEnabled = bool_1;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate method_2(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}
}
