using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class UcDrawArc3InputControl : UcDrawingInputControlBase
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

        public DoubleProperty Length
        {
            get => doubleProperty_0 ?? throw new UnreachableException("Length has no value.");
            private set
            {
                doubleProperty_0 = value;
                OnPropertyChanged(nameof(Length));
            }
        }

        public DoubleProperty Angle
        {
            get => doubleProperty_1 ?? throw new UnreachableException("Angle has no value.");
            private set
            {
                doubleProperty_1 = value;
                OnPropertyChanged(nameof(Angle));
            }
        }

        public UcDrawArc3InputControl() : this(CommandEnums.CommandStatusExtended.Step1)
        {
        }

        public UcDrawArc3InputControl(CommandEnums.CommandStatusExtended commandStatusExtended0)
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

        private void OnLengthLostFocus(object sender, RoutedEventArgs e)
        {
            Method9();
        }

        private void OnAngleLostFocus(object sender, RoutedEventArgs e)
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
                case CommandEnums.CommandStatusExtended.Step3:
                    {
                        Control? focusedElement2 = GetFocusedElement();
                        if (focusedElement2 != null)
                        {
                            if (focusedElement2.Equals(txtLength))
                            {
                                MoveFocus(txtLength, txtAngle, Method5());
                            }
                            else if (focusedElement2.Equals(txtAngle))
                            {
                                MoveFocus(txtAngle, null);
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
                                MoveFocus(txtStartPointY, txtLength);
                                StartPoint.SetPointYStatus(CommandEnums.InputPropertyStatus.Locked);
                            }
                        }
                        else if (focusedElement.Equals(txtStartPointY))
                        {
                            MoveFocus(txtStartPointY, txtLength, Method4());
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
            Method0();
            StartPoint.SetPoint(mousePoint.XWhole, mousePoint.YWhole);
            if (commandStatus == CommandEnums.CommandStatusExtended.Step2)
            {
                System.ArgumentNullException.ThrowIfNull(drawingObject);
                ((Arc3Parameter)drawingObject.ShapeParam).P2 = StartPoint.Point;
            }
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
                case CommandEnums.CommandStatusExtended.Step3:
                    if (drawingObject == null)
                    {
                        return mousePoint;
                    }
                    if (drawingObject.ShapeParam is not Arc3Parameter)
                    {
                        return mousePoint;
                    }
                    if (Length.Status == CommandEnums.InputPropertyStatus.Locked && Angle.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        mousePoint = HitUtil.LineEndpointFloating(StartPoint.Point, ConversionHelper.DegressToRadians(Angle.Value), Length.Value, roundToWhole: false);
                    }
                    else if (Length.Status == CommandEnums.InputPropertyStatus.Locked && Angle.Status == CommandEnums.InputPropertyStatus.Unlocked)
                    {
                        mousePoint = HitUtil.LineEndpointFloating(StartPoint.Point, ConversionHelper.DegressToRadians(Angle.Value), Length.Value, roundToWhole: false);
                        Angle.SetValue(LineHelper.LineAngle(StartPoint.Point, mousePoint));
                    }
                    else if (Length.Status == CommandEnums.InputPropertyStatus.Unlocked && Angle.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        mousePoint = HitUtil.LineEndpointFloating(StartPoint.Point, ConversionHelper.DegressToRadians(Angle.Value), Length.Value, roundToWhole: false);
                        Length.SetValue(PointHelper.Distance(StartPoint.Point, mousePoint));
                    }
                    else
                    {
                        Length.SetValue(PointHelper.Distance(StartPoint.Point, mousePoint));
                        Angle.SetValue(LineHelper.LineAngle(StartPoint.Point, mousePoint));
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
            return Length.Status == CommandEnums.InputPropertyStatus.Locked || Angle.Status == CommandEnums.InputPropertyStatus.Locked;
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
                case CommandEnums.CommandStatusExtended.Step3:
                    Method_1(true);
                    EnableDisableControls(false, txtStartPointX, txtStartPointY);
                    SetFocus(txtLength);
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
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
                Length = new DoubleProperty(txtLength);
            }
            else
            {
                doubleProperty_0.ResetStatus();
            }
            if (doubleProperty_1 == null)
            {
                Angle = new DoubleProperty(txtAngle);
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
            txtLength.IsVisible = visible;
            txtAngle.IsVisible = visible;
            IsVisible = visible;
        }

        private void Method2(bool bool_1)
        {
            txtStartPointX.IsEnabled = bool_1;
            txtStartPointY.IsEnabled = bool_1;
            txtLength.IsEnabled = bool_1;
            txtAngle.IsEnabled = bool_1;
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
            if (!IsLostFocusEligible(txtLength))
            {
                return false;
            }
            double double_ = txtLength.Text.ConvertToDoubleSafe();
            return (Length.Status == CommandEnums.InputPropertyStatus.Unlocked || Length.Status == CommandEnums.InputPropertyStatus.Locked) && !Length.Value.EqualsInPrecision4(double_);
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
            if (IsLostFocusEligible(txtLength))
            {
                Length.UpdateValue();
            }
        }

        private void Method10()
        {
            if (IsLostFocusEligible(txtAngle))
            {
                Angle.UpdateValue();
            }
        }

    }
}
