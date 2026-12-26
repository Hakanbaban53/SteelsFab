using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using Avalonia.Interactivity;
using System;
using System.Collections.Generic;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class UcEditArc2InputControl : UcArc2InputControlBase
    {
        private CommandEnums.CommandStatusExtended CommandStatus { get; set; }

        public UcEditArc2InputControl() : this(CommandEnums.CommandStatusExtended.Step1)
        {
        }

        public UcEditArc2InputControl(CommandEnums.CommandStatusExtended commandStatusExtended)
        {
            InitializeComponent();
            SetLanguangeDictionary();
            InitializeDrawingInputControl(commandStatusExtended);
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = this;
            _ = CommandStatus switch
            {
                CommandEnums.CommandStatusExtended.Step2 => txtLength.Focus(),
                CommandEnums.CommandStatusExtended.Step3 => txtRadius.Focus(),
                CommandEnums.CommandStatusExtended.None
                    or CommandEnums.CommandStatusExtended.Select
                    or CommandEnums.CommandStatusExtended.OperationFailed
                    or CommandEnums.CommandStatusExtended.EditProperty
                    or CommandEnums.CommandStatusExtended.Step1
                    or CommandEnums.CommandStatusExtended.Step4 => txtStartPointX.Focus(),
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
            CreateOrResetProperties(txtStartPointX, txtStartPointY, txtLength, txtAngle, txtRadius);
        }

        public override void OnKeyDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject, Avalonia.Input.Key key)
        {
            AdvanceArcFocus(commandStatus, key, txtLength, txtAngle, txtRadius, txtStartPointX, txtStartPointY);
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
                        mousePoint = HitUtil.LineEndpointFloating(StartPoint.Point, ConversionHelper.DegressToRadians(Angle.Value), Length.Value, roundToWhole: false);
                    }
                    else if (Length.Status == CommandEnums.InputPropertyStatus.Locked && Angle.Status == CommandEnums.InputPropertyStatus.Unlocked)
                    {
                        Angle.SetValue(LineHelper.LineAngle(StartPoint.Point, mousePoint));
                        mousePoint = HitUtil.LineEndpointFloating(StartPoint.Point, ConversionHelper.DegressToRadians(Angle.Value), Length.Value, roundToWhole: false);
                    }
                    else if (Length.Status == CommandEnums.InputPropertyStatus.Unlocked && Angle.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        Length.SetValue(PointHelper.Distance(StartPoint.Point, mousePoint));
                        mousePoint = HitUtil.LineEndpointFloating(StartPoint.Point, ConversionHelper.DegressToRadians(Angle.Value), Length.Value, roundToWhole: false);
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
                        double length = Math.Sqrt(Math.Pow(Radius.Value, 2.0) - Math.Pow(x, 2.0));
                        UnitPoint secondStart = LineHelper.LineMidpoint(arc3Parameter.P1, arc3Parameter.P3);
                        UnitPoint start = HitUtil.LineEndpointFloating(secondStart, ConversionHelper.DegressToRadians(num + 90.0), length, roundToWhole: false);
                        UnitPoint otherStart = HitUtil.LineEndpointFloating(secondStart, ConversionHelper.DegressToRadians(num - 90.0), length, roundToWhole: false);
                        UnitPoint unitPoint = HitUtil.LineEndpointFloating(start, ConversionHelper.DegressToRadians(num + 90.0), Radius.Value, roundToWhole: false);
                        UnitPoint otherUnitPoint = HitUtil.LineEndpointFloating(otherStart, ConversionHelper.DegressToRadians(num - 90.0), Radius.Value, roundToWhole: false);
                        List<UnitPoint> list = [arc3Parameter.P1, unitPoint, arc3Parameter.P3, arc3Parameter.P1];
                        CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(list);
                        if (direction == arc3Parameter.Direction)
                        {
                            mousePoint = unitPoint;
                        }
                        else
                        {
                            List<UnitPoint> unitPoints = [arc3Parameter.P1, otherUnitPoint, arc3Parameter.P3, arc3Parameter.P1];
                            direction = ShapeHelper.GetDirection(unitPoints);
                            mousePoint = (direction != arc3Parameter.Direction) ? unitPoint : otherUnitPoint;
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
            SetInputsEnabled(isEnabled: true);
            SetInputsVisible(false);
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

        private void SetInputsVisible(bool visible)
        {
            txtStartPointX.IsVisible = visible;
            txtStartPointY.IsVisible = visible;
            txtLength.IsVisible = visible;
            txtAngle.IsVisible = visible;
            txtRadius.IsVisible = visible;
            IsVisible = visible;
        }

        private void SetInputsEnabled(bool isEnabled)
        {
            txtStartPointX.IsEnabled = isEnabled;
            txtStartPointY.IsEnabled = isEnabled;
            txtLength.IsEnabled = isEnabled;
            txtAngle.IsEnabled = isEnabled;
            txtRadius.IsEnabled = isEnabled;
        }

    }
}
