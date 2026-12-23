using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcDrawArcInputControl : UcArcInputControlBase
    {
        public UcDrawArcInputControl() : this(CommandEnums.CommandStatusExtended.Step1)
        {
        }

        public UcDrawArcInputControl(CommandEnums.CommandStatusExtended commandStatusExtended0)
        {
            InitializeComponent();
            SetLanguangeDictionary();
            InitializeDrawingInputControl(commandStatusExtended0);
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = this;
            _ = txtCenterPointX.Focus();
        }

        private void TxtCenterPointXLostFocus(object sender, RoutedEventArgs e)
        {
            OnCenterPointXLostFocus(txtCenterPointX);
        }

        private void TxtCenterPointYLostFocus(object sender, RoutedEventArgs e)
        {
            OnCenterPointYLostFocus(txtCenterPointY);
        }

        private void TxtRadiusLostFocus(object sender, RoutedEventArgs e)
        {
            OnRadiusLostFocus(txtRadius);
        }

        private void TxtStartAngleLostFocus(object sender, RoutedEventArgs e)
        {
            OnStartAngleLostFocus(txtStartAngle);
        }

        private void TxtEndAngleLostFocus(object sender, RoutedEventArgs e)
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

        public override void OnKeyDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject, Avalonia.Input.Key key)
        {
            if (key != Avalonia.Input.Key.Enter)
            {
                return;
            }
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step2:
                    {
                        Control? focusedElement2 = GetFocusedElement();
                        if (focusedElement2 != null && focusedElement2.Equals(txtRadius))
                        {
                            MoveFocus(txtRadius, txtStartAngle, CanMoveFocusFromRadius(txtRadius));
                        }
                        break;
                    }
                case CommandEnums.CommandStatusExtended.Step3:
                    {
                        Control? focusedElement3 = GetFocusedElement();
                        if (focusedElement3 != null && focusedElement3.Equals(txtStartAngle))
                        {
                            MoveFocus(txtStartAngle, txtEndAngle, CanMoveFocusFromStartAngle(txtStartAngle));
                        }
                        break;
                    }
                case CommandEnums.CommandStatusExtended.Step4:
                    {
                        Control? focusedElement4 = GetFocusedElement();
                        if (focusedElement4 != null && focusedElement4.Equals(txtEndAngle))
                        {
                            OnEndAngleLostFocus(txtEndAngle);
                        }
                        break;
                    }
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Step1:
                    {
                        Control? focusedElement = GetFocusedElement();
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
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                default:
                    break;
            }
        }

        public override void OnMouseLeftButtonDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject)
        {
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step2:
                    ArgumentNullException.ThrowIfNull(drawingObject);
                    (drawingObject.ShapeParam as ArcParameter).Radius = Radius.Value;
                    break;
                case CommandEnums.CommandStatusExtended.Step3:
                    ArgumentNullException.ThrowIfNull(drawingObject);
                    (drawingObject.ShapeParam as ArcParameter).StartPoint = GetStartPoint();
                    break;
                case CommandEnums.CommandStatusExtended.Step4:
                    ArgumentNullException.ThrowIfNull(drawingObject);
                    (drawingObject.ShapeParam as ArcParameter).EndPoint = GetEndPoint();
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Step1:
                    CenterPoint.SetPoint(mousePoint.XWhole, mousePoint.YWhole);
                    break;
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                default:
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

        public override UnitPoint GetMousePoint(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject)
        {
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step2:
                    if (drawingObject == null)
                    {
                        return mousePoint;
                    }
                    if (drawingObject.ShapeParam is not ArcParameter arcParameter3)
                    {
                        return mousePoint;
                    }
                    if (Radius.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(LineHelper.LineAngle(CenterPoint.Point, mousePoint)), Radius.Value, bool0: false);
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
                    if (drawingObject.ShapeParam is not ArcParameter arcParameter2)
                    {
                        return mousePoint;
                    }
                    if (StartAngle.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(StartAngle.Value), Radius.Value, bool0: false);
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
                    if (drawingObject.ShapeParam is not ArcParameter arcParameter)
                    {
                        return mousePoint;
                    }
                    if (EndAngle.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(EndAngle.Value), Radius.Value, bool0: false);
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
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                default:
                    break;
            }
            SelectAllText(GetFocusedElement());
            return mousePoint;
        }

        public override bool CanStartOnKeyDown()
        {
            return CenterPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked || CenterPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked;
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
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step1:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
            return false;
        }

        public override bool CanCompleteOnKeyDown()
        {
            return EndAngle.Status == CommandEnums.InputPropertyStatus.Locked;
        }

        protected override void UpdateControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            Method_1(bool_1: true);
            Method0(false);
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    SetControlsVisibility(true, txtCenterPointX, txtCenterPointY);
                    SetFocus(txtCenterPointX);
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    SetControlsVisibility(true, txtCenterPointX, txtCenterPointY, txtRadius);
                    EnableDisableControls(false, txtCenterPointX, txtCenterPointY);
                    SetFocus(txtRadius);
                    break;
                case CommandEnums.CommandStatusExtended.Step3:
                    SetControlsVisibility(true, txtCenterPointX, txtCenterPointY, txtRadius, txtStartAngle);
                    EnableDisableControls(false, txtCenterPointX, txtCenterPointY, txtRadius);
                    SetFocus(txtStartAngle);
                    break;
                case CommandEnums.CommandStatusExtended.Step4:
                    Method0(true);
                    EnableDisableControls(false, txtCenterPointX, txtCenterPointY, txtRadius, txtStartAngle);
                    SetFocus(txtEndAngle);
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                default:
                    break;
            }
        }

        private void Method0(bool visible)
        {
            txtCenterPointX.IsVisible = visible;
            txtCenterPointY.IsVisible = visible;
            txtRadius.IsVisible = visible;
            txtStartAngle.IsVisible = visible;
            txtEndAngle.IsVisible = visible;
            IsVisible = visible;
        }

        private void Method_1(bool bool_1)
        {
            txtCenterPointX.IsEnabled = bool_1;
            txtCenterPointY.IsEnabled = bool_1;
            txtRadius.IsEnabled = bool_1;
            txtStartAngle.IsEnabled = bool_1;
            txtEndAngle.IsEnabled = bool_1;
        }

    }
}
