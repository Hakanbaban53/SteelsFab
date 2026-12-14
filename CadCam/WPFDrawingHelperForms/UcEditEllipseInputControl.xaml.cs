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

public partial class UcEditEllipseInputControl : UcEllipseInputControlBase, IComponentConnector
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

	private UcEditEllipseInputControl()
	{
		InitializeComponent();
	}

	public UcEditEllipseInputControl(CommandEnums.CommandStatusExtended commandStatusExtended_1)
	{
		InitializeComponent();
		InitializeDrawingInputControl(commandStatusExtended_1);
	}

	private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
	{
		DataContext = this;
		if (_CommandStatus == CommandEnums.CommandStatusExtended.Step2)
		{
			txtYRadius.Focus();
		}
		else if (_CommandStatus == CommandEnums.CommandStatusExtended.Step3)
		{
			txtXRadius.Focus();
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
			FrameworkElement focusedElement = GetFocusedElement();
			if (focusedElement != null && focusedElement.Equals(txtXRadius))
			{
				OnXRadiusLostFocus(txtXRadius);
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
		}
		SelectAllText(GetFocusedElement());
		return mousePoint;
	}

	public override bool CanCompleteOnKeyDown()
	{
		if (XRadius.Status != CommandEnums.InputPropertyStatus.Locked && YRadius.Status != CommandEnums.InputPropertyStatus.Locked)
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
			SetControlsVisibility(Visibility.Visible, txtYRadius);
			EnableDisableControls(false, txtCenterPointX, txtCenterPointY);
			SetFocus(txtYRadius);
			break;
		case CommandEnums.CommandStatusExtended.Step3:
			SetControlsVisibility(Visibility.Visible, txtXRadius);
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
