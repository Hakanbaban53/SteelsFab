using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcEditPointInputControl : UcPointInputControlBase, IComponentConnector
{
	private bool bool_0;

	private UcEditPointInputControl()
	{
		InitializeComponent();
	}

	public UcEditPointInputControl(CommandEnums.CommandStatusExtended commandStatusExtended_0)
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
	}

	public override bool CanCompleteOnKeyDown()
	{
		if (CenterPoint.Status.XStatus != CommandEnums.InputPropertyStatus.Locked && CenterPoint.Status.YStatus != CommandEnums.InputPropertyStatus.Locked)
		{
			return false;
		}
		return true;
	}

	public override void OnKeyDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject drawingObject, Key key)
	{
		if ((key != Key.Return && key != Key.Return) || (commandStatus != CommandEnums.CommandStatusExtended.None && commandStatus != CommandEnums.CommandStatusExtended.Step1))
		{
			return;
		}
		FrameworkElement focusedElement = GetFocusedElement();
		if (focusedElement == null)
		{
			return;
		}
		if (focusedElement.Equals(txtCenterPointX))
		{
			MoveFocus(txtCenterPointX, txtCenterPointY, CanMoveFocusFromCenterPointX(txtCenterPointX));
			if (CenterPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked)
			{
				MoveFocus(txtCenterPointY, null);
				CenterPoint.SetPointYStatus(CommandEnums.InputPropertyStatus.Locked);
			}
		}
		else if (focusedElement.Equals(txtCenterPointY))
		{
			MoveFocus(txtCenterPointY, null);
			if (CenterPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked)
			{
				CenterPoint.SetPointXStatus(CommandEnums.InputPropertyStatus.Locked);
			}
		}
	}

	public override UnitPoint GetMousePoint(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject drawingObject)
	{
		if (commandStatus == CommandEnums.CommandStatusExtended.None || commandStatus == CommandEnums.CommandStatusExtended.Step1)
		{
			CenterPoint.SetPoint(mousePoint.X, mousePoint.Y);
			mousePoint = CenterPoint.Point;
		}
		SelectAllText(GetFocusedElement());
		return mousePoint;
	}

	protected override void UpdateControl(CommandEnums.CommandStatusExtended commandStatus)
	{
		method_0(bool_1: true);
	}

	private void method_0(bool bool_1)
	{
		txtCenterPointX.IsEnabled = bool_1;
		txtCenterPointY.IsEnabled = bool_1;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate method_1(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}
}
