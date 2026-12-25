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
        private UnitPointProperty? startPointProperty;

        private DoubleProperty? lengthProperty;

        private DoubleProperty? angleProperty;

        public UnitPointProperty StartPoint
        {
            get => startPointProperty ?? throw new UnreachableException("StartPoint has no value.");
            private set
            {
                startPointProperty = value;
                OnPropertyChanged(nameof(StartPoint));
            }
        }

        public DoubleProperty Length
        {
            get => lengthProperty ?? throw new UnreachableException("Length has no value.");
            private set
            {
                lengthProperty = value;
                OnPropertyChanged(nameof(Length));
            }
        }

        public DoubleProperty Angle
        {
            get => angleProperty ?? throw new UnreachableException("Angle has no value.");
            private set
            {
                angleProperty = value;
                OnPropertyChanged(nameof(Angle));
            }
        }

        public UcDrawArc3InputControl() : this(CommandEnums.CommandStatusExtended.Step1)
        {
        }

        public UcDrawArc3InputControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            InitializeComponent();
            SetLanguangeDictionary();
            InitializeDrawingInputControl(commandStatus);
            DataContext = this;
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            _ = txtStartPointX.Focus();
        }

        private void OnStartPointXLostFocus(object sender, RoutedEventArgs e)
        {
            if (IsLostFocusEligible(txtStartPointX))
            {
                StartPoint.UpdatePointX();
            }
        }

        private void OnStartPointYLostFocus(object sender, RoutedEventArgs e)
        {
            if (IsLostFocusEligible(txtStartPointY))
            {
                StartPoint.UpdatePointY();
            }
        }

        private void OnLengthLostFocus(object sender, RoutedEventArgs e)
        {
            if (IsLostFocusEligible(txtLength))
            {
                Length.UpdateValue();
            }
        }

        private void OnAngleLostFocus(object sender, RoutedEventArgs e)
        {
            if (IsLostFocusEligible(txtAngle))
            {
                Angle.UpdateValue();
            }
        }

        protected override void InitializeDrawingInputControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            ResetInputs();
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
                        Control? focused = GetFocusedElement();
                        if (focused != null)
                        {
                            if (focused.Equals(txtLength))
                            {
                                MoveFocus(txtLength, txtAngle, HasNewValue(txtLength, Length.Value));
                            }
                            else if (focused.Equals(txtAngle))
                            {
                                MoveFocus(txtAngle, null);
                            }
                        }
                        break;
                    }
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Step1:
                    {
                        Control? focused = GetFocusedElement();
                        if (focused == null)
                        {
                            break;
                        }
                        if (focused.Equals(txtStartPointX))
                        {
                            MoveFocus(txtStartPointX, txtStartPointY, HasNewValue(txtStartPointX, StartPoint.Point.X));
                            if (StartPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked)
                            {
                                MoveFocus(txtStartPointY, txtLength);
                                StartPoint.SetPointYStatus(CommandEnums.InputPropertyStatus.Locked);
                            }
                        }
                        else if (focused.Equals(txtStartPointY))
                        {
                            MoveFocus(txtStartPointY, txtLength, HasNewValue(txtStartPointY, StartPoint.Point.Y));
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
            ResetInputs();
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
            ResetInputs();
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
                    bool lengthLocked = Length.Status == CommandEnums.InputPropertyStatus.Locked;
                    bool angleLocked = Angle.Status == CommandEnums.InputPropertyStatus.Locked;
                    if (lengthLocked || angleLocked)
                    {
                        mousePoint = HitUtil.LineEndpointFloating(StartPoint.Point, ConversionHelper.DegressToRadians(Angle.Value), Length.Value, roundToWhole: false);
                    }
                    if (!lengthLocked)
                    {
                        Length.SetValue(PointHelper.Distance(StartPoint.Point, mousePoint));
                    }
                    if (!angleLocked)
                    {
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
            EnableDisableControls(true, txtStartPointX, txtStartPointY, txtLength, txtAngle);
            ShowInputs(false);
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    SetControlsVisibility(true, txtStartPointX, txtStartPointY);
                    SetFocus(txtStartPointX);
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                case CommandEnums.CommandStatusExtended.Step3:
                    ShowInputs(true);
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

        private void ResetInputs()
        {
            if (startPointProperty == null)
            {
                StartPoint = new UnitPointProperty(txtStartPointX, txtStartPointY);
            }
            else
            {
                startPointProperty.ResetStatus();
            }
            if (lengthProperty == null)
            {
                Length = new DoubleProperty(txtLength);
            }
            else
            {
                lengthProperty.ResetStatus();
            }
            if (angleProperty == null)
            {
                Angle = new DoubleProperty(txtAngle);
            }
            else
            {
                angleProperty.ResetStatus();
            }
        }

        private void ShowInputs(bool visible)
        {
            txtStartPointX.IsVisible = visible;
            txtStartPointY.IsVisible = visible;
            txtLength.IsVisible = visible;
            txtAngle.IsVisible = visible;
            IsVisible = visible;
        }
    }
}
