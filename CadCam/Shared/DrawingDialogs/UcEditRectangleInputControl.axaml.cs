using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcEditRectangleInputControl : UcRectangleInputControlBase
    {
        public UcEditRectangleInputControl() : this(CommandEnums.CommandStatusExtended.Step1)
        {
        }

        public UcEditRectangleInputControl(CommandEnums.CommandStatusExtended commandStatusExtended0)
        {
            InitializeComponent();
            SetLanguangeDictionary();
            InitializeDrawingInputControl(commandStatusExtended0);
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = this;
            _ = txtWidth.Focus();
        }

        private void TxtStartPointXLostFocus(object sender, RoutedEventArgs e)
        {
            OnStartPointXLostFocus(txtStartPointX);
        }

        private void TxtStartPointYLostFocus(object sender, RoutedEventArgs e)
        {
            OnStartPointYLostFocus(txtStartPointY);
        }

        private void TxtWidthLostFocus(object sender, RoutedEventArgs e)
        {
            OnLengthLostFocus(txtWidth);
        }

        private void OnHeightLostFocus(object sender, RoutedEventArgs e)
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

        public override void OnKeyDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject, Avalonia.Input.Key key)
        {
            if (key != Avalonia.Input.Key.Enter || commandStatus != CommandEnums.CommandStatusExtended.Step2)
            {
                return;
            }
            Control? focusedElement = GetFocusedElement();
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

        public override void OnMouseLeftButtonDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject)
        {
            StartPoint.SetPoint(mousePoint.X, mousePoint.Y);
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
                    if (drawingObject.ShapeParam is not RectangleParameter rectangleParameter)
                    {
                        return mousePoint;
                    }
                    if (RectangleWidth.Status == CommandEnums.InputPropertyStatus.Locked && RectangleHeight.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        UnitPoint unitPoint = HitUtil.LineEndpointFloating(StartPoint.Point, ConversionHelper.DegressToRadians(LineHelper.LineAngle(StartPoint.Point, new UnitPoint(mousePoint.X, StartPoint.Point.Y))), RectangleWidth.Value, bool0: false);
                        UnitPoint unitPoint2 = HitUtil.LineEndpointFloating(StartPoint.Point, ConversionHelper.DegressToRadians(LineHelper.LineAngle(StartPoint.Point, new UnitPoint(StartPoint.Point.X, mousePoint.Y))), RectangleHeight.Value, bool0: false);
                        mousePoint = new UnitPoint(unitPoint.X, unitPoint2.Y);
                    }
                    else if (RectangleWidth.Status == CommandEnums.InputPropertyStatus.Locked && RectangleHeight.Status == CommandEnums.InputPropertyStatus.Unlocked)
                    {
                        mousePoint = new UnitPoint(HitUtil.LineEndpointFloating(StartPoint.Point, ConversionHelper.DegressToRadians(LineHelper.LineAngle(StartPoint.Point, new UnitPoint(mousePoint.X, StartPoint.Point.Y))), RectangleWidth.Value, bool0: false).X, mousePoint.Y);
                        RectangleHeight.SetValue(Math.Abs(StartPoint.Point.Y - mousePoint.Y));
                    }
                    else if (RectangleWidth.Status == CommandEnums.InputPropertyStatus.Unlocked && RectangleHeight.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        UnitPoint unitPoint3 = HitUtil.LineEndpointFloating(StartPoint.Point, ConversionHelper.DegressToRadians(LineHelper.LineAngle(StartPoint.Point, new UnitPoint(StartPoint.Point.X, mousePoint.Y))), RectangleHeight.Value, bool0: false);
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
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step3:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
            SelectAllText(GetFocusedElement());
            return mousePoint;
        }

        public override bool CanCompleteOnKeyDown()
        {
            return RectangleWidth.Status == CommandEnums.InputPropertyStatus.Locked || RectangleHeight.Status == CommandEnums.InputPropertyStatus.Locked;
        }

        protected override void UpdateControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            Method0(false);
            if (commandStatus == CommandEnums.CommandStatusExtended.Step2)
            {
                SetControlsVisibility(true, txtWidth, txtHeight);
                EnableDisableControls(false, txtStartPointX, txtStartPointY);
                SetFocus(txtWidth);
            }
        }

        private void Method0(bool visible)
        {
            txtStartPointX.IsVisible = visible;
            txtStartPointY.IsVisible = visible;
            txtWidth.IsVisible = visible;
            txtHeight.IsVisible = visible;
            IsVisible = visible;
        }
    }
}
