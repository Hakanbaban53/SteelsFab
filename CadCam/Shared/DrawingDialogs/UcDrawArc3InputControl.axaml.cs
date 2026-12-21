using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcDrawArc3InputControl : UcDrawingInputControlBase
    {
        private UnitPointProperty unitPointProperty_0;

        private DoubleProperty doubleProperty_0;

        private DoubleProperty doubleProperty_1;

        public UnitPointProperty StartPoint
        {
            get => unitPointProperty_0;
            private set
            {
                unitPointProperty_0 = value;
                OnPropertyChanged(nameof(StartPoint));
            }
        }

        public DoubleProperty Length
        {
            get => doubleProperty_0;
            private set
            {
                doubleProperty_0 = value;
                OnPropertyChanged(nameof(Length));
            }
        }

        public DoubleProperty Angle
        {
            get => doubleProperty_1;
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

        private void txtStartPointX_LostFocus(object sender, RoutedEventArgs e)
        {
            method_7();
        }

        private void txtStartPointY_LostFocus(object sender, RoutedEventArgs e)
        {
            method_8();
        }

        private void txtLength_LostFocus(object sender, RoutedEventArgs e)
        {
            method_9();
        }

        private void txtAngle_LostFocus(object sender, RoutedEventArgs e)
        {
            method_10();
        }

        protected override void InitializeDrawingInputControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            method_0();
            UpdateControl(commandStatus);
        }

        public override void OnKeyDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject drawingObject, Avalonia.Input.Key key)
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
                        Control focusedElement2 = GetFocusedElement();
                        if (focusedElement2 != null)
                        {
                            if (focusedElement2.Equals(txtLength))
                            {
                                MoveFocus(txtLength, txtAngle, method_5());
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
                        Control focusedElement = GetFocusedElement();
                        if (focusedElement == null)
                        {
                            break;
                        }
                        if (focusedElement.Equals(txtStartPointX))
                        {
                            MoveFocus(txtStartPointX, txtStartPointY, method_3());
                            if (StartPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked)
                            {
                                MoveFocus(txtStartPointY, txtLength);
                                StartPoint.SetPointYStatus(CommandEnums.InputPropertyStatus.Locked);
                            }
                        }
                        else if (focusedElement.Equals(txtStartPointY))
                        {
                            MoveFocus(txtStartPointY, txtLength, method_4());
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

        public override void OnMouseLeftButtonDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject drawingObject)
        {
            method_0();
            StartPoint.SetPoint(mousePoint.XWhole, mousePoint.YWhole);
            if (commandStatus == CommandEnums.CommandStatusExtended.Step2)
            {
                System.ArgumentNullException.ThrowIfNull(drawingObject);
                (drawingObject.ShapeParam as Arc3Parameter).P2 = StartPoint.Point;
            }
            UpdateControl(commandStatus);
        }

        public override void OnCompleteAndRepeateNew(CommandEnums.CommandStatusExtended commandStatus)
        {
            method_0();
            UpdateControl(commandStatus);
        }

        public override UnitPoint GetMousePoint(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject drawingObject)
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
                        mousePoint = HitUtil.LineEndpointFloating(StartPoint.Point, ConversionHelper.DegressToRadians(Angle.Value), Length.Value, bool0: false);
                    }
                    else if (Length.Status == CommandEnums.InputPropertyStatus.Locked && Angle.Status == CommandEnums.InputPropertyStatus.Unlocked)
                    {
                        mousePoint = HitUtil.LineEndpointFloating(StartPoint.Point, ConversionHelper.DegressToRadians(Angle.Value), Length.Value, bool0: false);
                        Angle.SetValue(LineHelper.LineAngle(StartPoint.Point, mousePoint));
                    }
                    else if (Length.Status == CommandEnums.InputPropertyStatus.Unlocked && Angle.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        mousePoint = HitUtil.LineEndpointFloating(StartPoint.Point, ConversionHelper.DegressToRadians(Angle.Value), Length.Value, bool0: false);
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
            method_2(bool_1: true);
            method_1(false);
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    SetControlsVisibility(true, txtStartPointX, txtStartPointY);
                    SetFocus(txtStartPointX);
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                case CommandEnums.CommandStatusExtended.Step3:
                    method_1(true);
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

        private void method_0()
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
        }

        private void method_1(bool visible)
        {
            txtStartPointX.IsVisible = visible;
            txtStartPointY.IsVisible = visible;
            txtLength.IsVisible = visible;
            txtAngle.IsVisible = visible;
            IsVisible = visible;
        }

        private void method_2(bool bool_1)
        {
            txtStartPointX.IsEnabled = bool_1;
            txtStartPointY.IsEnabled = bool_1;
            txtLength.IsEnabled = bool_1;
            txtAngle.IsEnabled = bool_1;
        }

        private bool method_3()
        {
            if (!IsLostFocusEligible(txtStartPointX))
            {
                return false;
            }
            double double_ = txtStartPointX.Text.ConvertToDoubleSafe();
            return (StartPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Unlocked || StartPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked) && !StartPoint.Point.X.EqualsInPrecision4(double_);
        }

        private bool method_4()
        {
            if (!IsLostFocusEligible(txtStartPointY))
            {
                return false;
            }
            double double_ = txtStartPointY.Text.ConvertToDoubleSafe();
            return (StartPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Unlocked || StartPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked) && !StartPoint.Point.Y.EqualsInPrecision4(double_);
        }

        private bool method_5()
        {
            if (!IsLostFocusEligible(txtLength))
            {
                return false;
            }
            double double_ = txtLength.Text.ConvertToDoubleSafe();
            return (Length.Status == CommandEnums.InputPropertyStatus.Unlocked || Length.Status == CommandEnums.InputPropertyStatus.Locked) && !Length.Value.EqualsInPrecision4(double_);
        }

        private void method_7()
        {
            if (IsLostFocusEligible(txtStartPointX))
            {
                StartPoint.UpdatePointX();
            }
        }

        private void method_8()
        {
            if (IsLostFocusEligible(txtStartPointY))
            {
                StartPoint.UpdatePointY();
            }
        }

        private void method_9()
        {
            if (IsLostFocusEligible(txtLength))
            {
                Length.UpdateValue();
            }
        }

        private void method_10()
        {
            if (IsLostFocusEligible(txtAngle))
            {
                Angle.UpdateValue();
            }
        }

    }
}
