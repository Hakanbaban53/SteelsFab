using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcDrawRectangleInputControl : UcRectangleInputControlBase
    {
        public UcDrawRectangleInputControl() : this(CommandEnums.CommandStatusExtended.Step1)
        {
        }

        public UcDrawRectangleInputControl(CommandEnums.CommandStatusExtended commandStatusExtended0)
        {
            InitializeComponent();
            SetLanguangeDictionary();
            InitializeDrawingInputControl(commandStatusExtended0);
            DataContext = this;
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            _ = txtStartPointX.Focus();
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
            if (key != Avalonia.Input.Key.Enter)
            {
                return;
            }
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step2:
                    {
                        Control? focusedElement2 = GetFocusedElement();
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
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step3:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
        }

        public override void OnMouseLeftButtonDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject)
        {
            StartPoint.SetPoint(mousePoint.XWhole, mousePoint.YWhole);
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
                    if (drawingObject.ShapeParam is not RectangleParameter rectangleParameter)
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

        public override bool CanStartOnKeyDown()
        {
            return StartPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked || StartPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked;
        }

        public override bool CanCompleteOnKeyDown()
        {
            return RectangleWidth.Status == CommandEnums.InputPropertyStatus.Locked || RectangleHeight.Status == CommandEnums.InputPropertyStatus.Locked;
        }

        protected override void UpdateControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            Method_1(bool_1: true);
            Method0(false);
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    SetControlsVisibility(true, txtStartPointX, txtStartPointY);
                    SetFocus(txtStartPointX);
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    Method0(true);
                    EnableDisableControls(false, txtStartPointX, txtStartPointY);
                    SetFocus(txtWidth);
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step3:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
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

        private void Method_1(bool bool_1)
        {
            txtStartPointX.IsEnabled = bool_1;
            txtStartPointY.IsEnabled = bool_1;
            txtWidth.IsEnabled = bool_1;
            txtHeight.IsEnabled = bool_1;
        }
    }
}
