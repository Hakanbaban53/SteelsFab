using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcEditArc2InputControl : UcArc2InputControlBase
    {
        [field: CompilerGenerated]
        private CommandEnums.CommandStatusExtended CommandStatus
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public UcEditArc2InputControl() : this(CommandEnums.CommandStatusExtended.Step1)
        {
        }

        public UcEditArc2InputControl(CommandEnums.CommandStatusExtended commandStatusExtended1)
        {
            InitializeComponent();
            SetLanguangeDictionary();
            InitializeDrawingInputControl(commandStatusExtended1);
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = this;
            _ = CommandStatus switch
            {
                CommandEnums.CommandStatusExtended.Step2 => txtLength.Focus(),
                CommandEnums.CommandStatusExtended.Step3 => txtRadius.Focus(),
                CommandEnums.CommandStatusExtended.None => throw new NotImplementedException(),
                CommandEnums.CommandStatusExtended.Select => throw new NotImplementedException(),
                CommandEnums.CommandStatusExtended.OperationFailed => throw new NotImplementedException(),
                CommandEnums.CommandStatusExtended.EditProperty => throw new NotImplementedException(),
                CommandEnums.CommandStatusExtended.Step1 => throw new NotImplementedException(),
                CommandEnums.CommandStatusExtended.Step4 => throw new NotImplementedException(),
                _ => txtStartPointX.Focus(),
            };
        }

        private void TxtStartPointXLostFocus(object sender, RoutedEventArgs e)
        {
            OnStartPointXLostFocus(txtStartPointX);
        }

        private void TxtStartPointYLostFocus(object sender, RoutedEventArgs e)
        {
            OnStartPointYLostFocus(txtStartPointY);
        }

        private void TxtLengthLostFocus(object sender, RoutedEventArgs e)
        {
            OnLengthLostFocus(txtLength);
        }

        private void TxtAngleLostFocus(object sender, RoutedEventArgs e)
        {
            OnAngleLostFocus(txtAngle);
        }

        private void TxtRadiusLostFocus(object sender, RoutedEventArgs e)
        {
            OnRadiusLostFocus(txtRadius);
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
            if (Radius == null)
            {
                Radius = new DoubleProperty(txtRadius);
            }
            else
            {
                Radius.ResetStatus();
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
                        if (focusedElement2 != null)
                        {
                            if (focusedElement2.Equals(txtLength))
                            {
                                MoveFocus(txtLength, txtAngle, CanMoveFocusFromLength(txtLength));
                            }
                            else if (focusedElement2.Equals(txtAngle))
                            {
                                MoveFocus(txtAngle, null);
                            }
                        }
                        break;
                    }
                case CommandEnums.CommandStatusExtended.Step3:
                    {
                        Control? focusedElement3 = GetFocusedElement();
                        if (focusedElement3 != null && focusedElement3.Equals(txtRadius) && IsValidRadius(txtRadius.Text.ConvertToDoubleSafe()))
                        {
                            OnRadiusLostFocus(txtRadius);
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
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
        }

        public override void OnMouseLeftButtonDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject)
        {
            CommandStatus = commandStatus;
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step2:
                    StartPoint.SetPoint(mousePoint.X, mousePoint.Y);
                    break;
                case CommandEnums.CommandStatusExtended.Step3:
                    {
                        ArgumentNullException.ThrowIfNull(drawingObject);
                        Arc3Parameter? arc3Parameter = drawingObject.ShapeParam as Arc3Parameter;
                        StartPoint.SetPoint(mousePoint.X, mousePoint.Y);
                        MinRadius = (PointHelper.Distance((arc3Parameter ?? throw new UnreachableException("arc3Parameter has no value.")).P1, arc3Parameter.P3) / 2.0).RoundToThreePrecision();
                        break;
                    }
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step1:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
            UpdateControl(commandStatus);
        }

        public override UnitPoint GetMousePoint(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject)
        {
            if (drawingObject == null)
            {
                return mousePoint;
            }
            if (drawingObject.ShapeParam is not Arc3Parameter arc3Parameter)
            {
                return mousePoint;
            }
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step2:
                    if (Length.Status == CommandEnums.InputPropertyStatus.Locked && Angle.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        mousePoint = HitUtil.LineEndpointFloating(StartPoint.Point, ConversionHelper.DegressToRadians(Angle.Value), Length.Value, bool0: false);
                    }
                    else if (Length.Status == CommandEnums.InputPropertyStatus.Locked && Angle.Status == CommandEnums.InputPropertyStatus.Unlocked)
                    {
                        Angle.SetValue(LineHelper.LineAngle(StartPoint.Point, mousePoint));
                        mousePoint = HitUtil.LineEndpointFloating(StartPoint.Point, ConversionHelper.DegressToRadians(Angle.Value), Length.Value, bool0: false);
                    }
                    else if (Length.Status == CommandEnums.InputPropertyStatus.Unlocked && Angle.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        Length.SetValue(PointHelper.Distance(StartPoint.Point, mousePoint));
                        mousePoint = HitUtil.LineEndpointFloating(StartPoint.Point, ConversionHelper.DegressToRadians(Angle.Value), Length.Value, bool0: false);
                    }
                    else
                    {
                        Length.SetValue(PointHelper.Distance(StartPoint.Point, mousePoint));
                        Angle.SetValue(LineHelper.LineAngle(StartPoint.Point, mousePoint));
                    }
                    break;
                case CommandEnums.CommandStatusExtended.Step3:
                    if (Radius.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        double num = LineHelper.LineAngle(arc3Parameter.P1, arc3Parameter.P3);
                        double x = PointHelper.Distance(arc3Parameter.P1, arc3Parameter.P3) / 2.0;
                        double double_ = Math.Sqrt(Math.Pow(Radius.Value, 2.0) - Math.Pow(x, 2.0));
                        UnitPoint unitPoint_ = LineHelper.LineMidpoint(arc3Parameter.P1, arc3Parameter.P3);
                        UnitPoint unitPoint_2 = HitUtil.LineEndpointFloating(unitPoint_, ConversionHelper.DegressToRadians(num + 90.0), double_, bool0: false);
                        UnitPoint unitPoint_3 = HitUtil.LineEndpointFloating(unitPoint_, ConversionHelper.DegressToRadians(num - 90.0), double_, bool0: false);
                        UnitPoint unitPoint = HitUtil.LineEndpointFloating(unitPoint_2, ConversionHelper.DegressToRadians(num + 90.0), Radius.Value, bool0: false);
                        UnitPoint unitPoint2 = HitUtil.LineEndpointFloating(unitPoint_3, ConversionHelper.DegressToRadians(num - 90.0), Radius.Value, bool0: false);
                        List<UnitPoint> list = [arc3Parameter.P1, unitPoint, arc3Parameter.P3, arc3Parameter.P1];
                        CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(list);
                        if (direction == arc3Parameter.Direction)
                        {
                            mousePoint = unitPoint;
                        }
                        else
                        {
                            List<UnitPoint> list2 = [arc3Parameter.P1, unitPoint2, arc3Parameter.P3, arc3Parameter.P1];
                            direction = ShapeHelper.GetDirection(list2);
                            mousePoint = (direction != arc3Parameter.Direction) ? unitPoint : unitPoint2;
                        }
                        Radius.SetValue(Radius.Value);
                    }
                    else
                    {
                        Radius.SetValue(arc3Parameter.Radius);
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
            SelectAllText(GetFocusedElement());
            return mousePoint;
        }

        public override bool CanCompleteOnKeyDown()
        {
            return Length.Status == CommandEnums.InputPropertyStatus.Locked || Angle.Status == CommandEnums.InputPropertyStatus.Locked || (Radius.Status == CommandEnums.InputPropertyStatus.Locked && IsValidRadius(Radius.Value));
        }

        protected override void UpdateControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            Method_1(bool_1: true);
            Method0(false);
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step2:
                    SetControlsVisibility(true, txtLength, txtAngle);
                    EnableDisableControls(false, txtStartPointX, txtStartPointY);
                    SetFocus(txtLength);
                    break;
                case CommandEnums.CommandStatusExtended.Step3:
                    SetControlsVisibility(true, txtRadius);
                    EnableDisableControls(false, txtStartPointX, txtStartPointY, txtLength, txtAngle);
                    SetFocus(txtRadius);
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
        }

        private void Method0(bool visible)
        {
            txtStartPointX.IsVisible = visible;
            txtStartPointY.IsVisible = visible;
            txtLength.IsVisible = visible;
            txtAngle.IsVisible = visible;
            txtRadius.IsVisible = visible;
            IsVisible = visible;
        }

        private void Method_1(bool bool_1)
        {
            txtStartPointX.IsEnabled = bool_1;
            txtStartPointY.IsEnabled = bool_1;
            txtLength.IsEnabled = bool_1;
            txtAngle.IsEnabled = bool_1;
            txtRadius.IsEnabled = bool_1;
        }

    }
}
