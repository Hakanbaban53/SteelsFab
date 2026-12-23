using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls
{
    public partial class UcMoveCopyInputControl : UcMoveCopyInputControlBase
    {
        public UcMoveCopyInputControl() : this(CommandEnums.CommandStatusExtended.Step1)
        {
        }

        public UcMoveCopyInputControl(CommandEnums.CommandStatusExtended commandStatusExtended0)
        {
            InitializeComponent();
            SetLanguangeDictionary();
            InitializeDrawingInputControl(CommandEnums.CommandStatusExtended.Step1);
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = this;
            _ = txtReferencePointX.Focus();
        }

        private void TxtReferencePointXLostFocus(object sender, RoutedEventArgs e)
        {
            OnReferencePointXLostFocus(txtReferencePointX);
        }

        private void TxtReferencePointYLostFocus(object sender, RoutedEventArgs e)
        {
            OnReferencePointYLostFocus(txtReferencePointY);
        }

        private void TxtLengthLostFocus(object sender, RoutedEventArgs e)
        {
            OnLengthLostFocus(txtLength);
        }

        private void TxtAngleLostFocus(object sender, RoutedEventArgs e)
        {
            OnAngleLostFocus(txtAngle);
        }

        protected override void InitializeDrawingInputControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            InitializeProperties();
            UpdateControl(commandStatus);
        }

        protected override void InitializeProperties()
        {
            if (ReferencePoint == null)
            {
                ReferencePoint = new UnitPointProperty(txtReferencePointX, txtReferencePointY);
            }
            else
            {
                ReferencePoint.ResetStatus();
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
                                MoveFocus(txtLength, txtAngle, CanMoveFocusFromAngle(txtAngle));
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
                        if (focusedElement.Equals(txtReferencePointX))
                        {
                            MoveFocus(txtReferencePointX, txtReferencePointY, CanMoveFocusFromReferencePointX(txtReferencePointX));
                            if (ReferencePoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked)
                            {
                                MoveFocus(txtReferencePointY, txtLength);
                                ReferencePoint.SetPointYStatus(CommandEnums.InputPropertyStatus.Locked);
                            }
                        }
                        else if (focusedElement.Equals(txtReferencePointY))
                        {
                            MoveFocus(txtReferencePointY, txtLength, CanMoveFocusFromReferencePointY(txtReferencePointY));
                            if (ReferencePoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked)
                            {
                                ReferencePoint.SetPointXStatus(CommandEnums.InputPropertyStatus.Locked);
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
            ReferencePoint.SetPoint(mousePoint.X, mousePoint.Y);
            UpdateControl(commandStatus);
        }

        public override void OnCompleteAndRepeate(CommandEnums.CommandStatusExtended commandStatus)
        {
            InitializeProperties();
            UpdateControl(commandStatus);
        }

        public override UnitPoint GetMousePoint(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject)
        {
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step2:
                    if (Length.Status == CommandEnums.InputPropertyStatus.Locked && Angle.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        mousePoint = HitUtil.LineEndpointFloating(ReferencePoint.Point, ConversionHelper.DegressToRadians(Angle.Value), Length.Value, bool0: false);
                    }
                    else if (Length.Status == CommandEnums.InputPropertyStatus.Locked && Angle.Status == CommandEnums.InputPropertyStatus.Unlocked)
                    {
                        Angle.SetValue(LineHelper.LineAngle(ReferencePoint.Point, mousePoint));
                        mousePoint = HitUtil.LineEndpointFloating(ReferencePoint.Point, ConversionHelper.DegressToRadians(Angle.Value), Length.Value, bool0: false);
                    }
                    else if (Length.Status == CommandEnums.InputPropertyStatus.Unlocked && Angle.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        Length.SetValue(PointHelper.Distance(ReferencePoint.Point, mousePoint));
                        mousePoint = HitUtil.LineEndpointFloating(ReferencePoint.Point, ConversionHelper.DegressToRadians(Angle.Value), Length.Value, bool0: false);
                    }
                    else
                    {
                        Length.SetValue(PointHelper.Distance(ReferencePoint.Point, mousePoint));
                        Angle.SetValue(LineHelper.LineAngle(ReferencePoint.Point, mousePoint));
                    }
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Step1:
                    ReferencePoint.SetPoint(mousePoint.X, mousePoint.Y);
                    mousePoint = ReferencePoint.Point;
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
            return ReferencePoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked || ReferencePoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked;
        }

        public override bool CanCompleteOnKeyDown()
        {
            return Length.Status == CommandEnums.InputPropertyStatus.Locked || Angle.Status == CommandEnums.InputPropertyStatus.Locked;
        }

        protected override void UpdateControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            Method_1(bool_1: true);
            Method0(false);
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    SetControlsVisibility(true, txtReferencePointX, txtReferencePointY);
                    SetFocus(txtReferencePointX);
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    Method0(true);
                    EnableDisableControls(false, txtReferencePointX, txtReferencePointY);
                    SetFocus(txtLength);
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
            txtReferencePointX.IsVisible = visible;
            txtReferencePointY.IsVisible = visible;
            txtLength.IsVisible = visible;
            txtAngle.IsVisible = visible;
            IsVisible = visible;
        }

        private void Method_1(bool bool_1)
        {
            txtReferencePointX.IsEnabled = bool_1;
            txtReferencePointY.IsEnabled = bool_1;
            txtLength.IsEnabled = bool_1;
            txtAngle.IsEnabled = bool_1;
        }

    }
}
