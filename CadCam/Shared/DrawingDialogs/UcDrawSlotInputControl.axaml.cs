using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class UcDrawSlotInputControl : UcDrawingInputControlBase
    {
        private UnitPointProperty? unitPointProperty_0;

        private DoubleProperty? doubleProperty_0;

        private DoubleProperty? doubleProperty_1;

        public UnitPointProperty StartPoint
        {
            get => unitPointProperty_0 ?? throw new UnreachableException("StartPoint has no value.");
            private set
            {
                unitPointProperty_0 = value;
                OnPropertyChanged(nameof(StartPoint));
            }
        }

        public DoubleProperty SlotWidth
        {
            get => doubleProperty_0 ?? throw new UnreachableException("SlotWidth has no value.");
            private set
            {
                doubleProperty_0 = value;
                OnPropertyChanged(nameof(SlotWidth));
            }
        }

        public DoubleProperty SlotHeight
        {
            get => doubleProperty_1 ?? throw new UnreachableException("SlotHeight has no value.");
            private set
            {
                doubleProperty_1 = value;
                OnPropertyChanged(nameof(SlotHeight));
            }
        }

        public UcDrawSlotInputControl() : this(CommandEnums.CommandStatusExtended.Step1)
        {
        }

        public UcDrawSlotInputControl(CommandEnums.CommandStatusExtended commandStatusExtended0)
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

        private void OnStartPointXLostFocus(object sender, RoutedEventArgs e)
        {
            Method7();
        }

        private void OnStartPointYLostFocus(object sender, RoutedEventArgs e)
        {
            Method8();
        }

        private void OnWidthLostFocus(object sender, RoutedEventArgs e)
        {
            Method9();
        }

        private void OnHeightLostFocus(object sender, RoutedEventArgs e)
        {
            Method10();
        }

        protected override void InitializeDrawingInputControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            Method0();
            UpdateControl(commandStatus);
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
                            MoveFocus(txtWidth, txtHeight, Method5());
                            if (SlotWidth.Status == CommandEnums.InputPropertyStatus.Locked)
                            {
                                MoveFocus(txtHeight, null);
                                SlotHeight.SetStatus(CommandEnums.InputPropertyStatus.Locked);
                            }
                        }
                        else if (focusedElement2.Equals(txtHeight))
                        {
                            MoveFocus(txtHeight, null);
                            if (SlotHeight.Status == CommandEnums.InputPropertyStatus.Locked)
                            {
                                SlotWidth.SetStatus(CommandEnums.InputPropertyStatus.Locked);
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
                            MoveFocus(txtStartPointX, txtStartPointY, Method3());
                            if (StartPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked)
                            {
                                MoveFocus(txtStartPointY, txtWidth);
                                StartPoint.SetPointYStatus(CommandEnums.InputPropertyStatus.Locked);
                            }
                        }
                        else if (focusedElement.Equals(txtStartPointY))
                        {
                            MoveFocus(txtStartPointY, txtWidth, Method4());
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
            Method0();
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
                    if (drawingObject.ShapeParam is not OvalParameter ovalParameter)
                    {
                        return mousePoint;
                    }
                    if (SlotWidth.Status == CommandEnums.InputPropertyStatus.Locked && SlotHeight.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        mousePoint = new UnitPoint(StartPoint.Point.X + SlotWidth.Value, StartPoint.Point.Y + SlotHeight.Value);
                    }
                    else if (SlotWidth.Status == CommandEnums.InputPropertyStatus.Locked && SlotHeight.Status == CommandEnums.InputPropertyStatus.Unlocked)
                    {
                        mousePoint = new UnitPoint(StartPoint.Point.X + SlotWidth.Value, mousePoint.Y);
                        SlotHeight.SetValue(StartPoint.Point.Y + Math.Abs(mousePoint.Y));
                    }
                    else if (SlotWidth.Status == CommandEnums.InputPropertyStatus.Unlocked && SlotHeight.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        mousePoint = new UnitPoint(mousePoint.X, StartPoint.Point.Y + SlotHeight.Value);
                        SlotWidth.SetValue(StartPoint.Point.X + Math.Abs(mousePoint.X));
                    }
                    else
                    {
                        SlotWidth.SetValue(ovalParameter.Width);
                        SlotHeight.SetValue(ovalParameter.Height);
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
            return SlotWidth.Status == CommandEnums.InputPropertyStatus.Locked || SlotHeight.Status == CommandEnums.InputPropertyStatus.Locked;
        }

        protected override void UpdateControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            Method2(bool_1: true);
            Method_1(false);
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    SetControlsVisibility(true, txtStartPointX, txtStartPointY);
                    SetFocus(txtStartPointX);
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    Method_1(true);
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

        private void Method0()
        {
            if (unitPointProperty_0 == null)
            {
                StartPoint = new UnitPointProperty(txtStartPointX, txtStartPointY);
            }
            else
            {
                unitPointProperty_0.ResetStatus();
            }
            if (doubleProperty_0 == null)
            {
                SlotWidth = new DoubleProperty(txtWidth);
            }
            else
            {
                doubleProperty_0.ResetStatus();
            }
            if (doubleProperty_1 == null)
            {
                SlotHeight = new DoubleProperty(txtHeight);
            }
            else
            {
                doubleProperty_1.ResetStatus();
            }
        }

        private void Method_1(bool visible)
        {
            txtStartPointX.IsVisible = visible;
            txtStartPointY.IsVisible = visible;
            txtWidth.IsVisible = visible;
            txtHeight.IsVisible = visible;
            IsVisible = visible;
        }

        private void Method2(bool bool_1)
        {
            txtStartPointX.IsEnabled = bool_1;
            txtStartPointY.IsEnabled = bool_1;
            txtWidth.IsEnabled = bool_1;
            txtHeight.IsEnabled = bool_1;
        }

        private bool Method3()
        {
            if (!IsLostFocusEligible(txtStartPointX))
            {
                return false;
            }
            double double_ = txtStartPointX.Text.ConvertToDoubleSafe();
            return (StartPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Unlocked || StartPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked) && !StartPoint.Point.X.EqualsInPrecision4(double_);
        }

        private bool Method4()
        {
            if (!IsLostFocusEligible(txtStartPointY))
            {
                return false;
            }
            double double_ = txtStartPointY.Text.ConvertToDoubleSafe();
            return (StartPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Unlocked || StartPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked) && !StartPoint.Point.Y.EqualsInPrecision4(double_);
        }

        private bool Method5()
        {
            if (!IsLostFocusEligible(txtWidth))
            {
                return false;
            }
            double double_ = txtWidth.Text.ConvertToDoubleSafe();
            return (SlotWidth.Status == CommandEnums.InputPropertyStatus.Unlocked || SlotWidth.Status == CommandEnums.InputPropertyStatus.Locked) && !SlotWidth.Value.EqualsInPrecision4(double_);
        }

        private void Method7()
        {
            if (IsLostFocusEligible(txtStartPointX))
            {
                StartPoint.UpdatePointX();
            }
        }

        private void Method8()
        {
            if (IsLostFocusEligible(txtStartPointY))
            {
                StartPoint.UpdatePointY();
            }
        }

        private void Method9()
        {
            if (IsLostFocusEligible(txtWidth))
            {
                SlotWidth.UpdateValue();
            }
        }

        private void Method10()
        {
            if (IsLostFocusEligible(txtHeight))
            {
                SlotHeight.UpdateValue();
            }
        }
    }
}
